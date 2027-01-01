namespace SurvivorsGame
{
    using Godot;
    using System;
    using System.Diagnostics;
    using System.IO;
    using System.Threading.Tasks;
    using System.Collections.Generic;

    public partial class WebMusicPlayer : Node
    {
        public static WebMusicPlayer Instance;

        public event Action<string> StatusChanged;
        public event Action<string, float> TrackLoaded;

        private AudioStreamPlayer _player;
        private HttpRequest _http;
        private string _cacheDir;

        public bool IsPlaying => _player.IsPlaying() && !_player.StreamPaused;
        public float PlaybackPosition => _player.GetPlaybackPosition();
        public float TrackLength => (float)(_player.Stream?.GetLength() ?? 0.0);

        public override void _Ready()
        {
            Instance = this;
            ProcessMode = ProcessModeEnum.Always;

            _player = new AudioStreamPlayer
            {
                Bus = "Music"
            };
            AddChild(_player);

            _http = new HttpRequest();
            _http.RequestCompleted += OnDirectDownloadCompleted;
            AddChild(_http);

            _cacheDir = ProjectSettings.GlobalizePath("user://music_cache");
            Directory.CreateDirectory(_cacheDir);
        }

        public override void _ExitTree()
        {
            if (Instance == this) Instance = null;
        }

        public async void LoadTrackAsync(string url)
        {
            url = url.Trim();
            if (string.IsNullOrEmpty(url)) return;

            StatusChanged?.Invoke("Fetching audio.");

            if (url.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase) ||
                url.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase))
            {
                _http.CancelRequest();
                Error err = _http.Request(url);
                if (err != Error.Ok)
                {
                    StatusChanged?.Invoke($"Request error: {err}");
                }
                return;
            }

            await DownloadWithYtDlpAsync(url);
        }

        private void OnDirectDownloadCompleted(long result, long responseCode, string[] headers, byte[] body)
        {
            if (responseCode != 200 || body.Length == 0)
            {
                StatusChanged?.Invoke($"Download failed (HTTP {responseCode})");
                return;
            }

            AudioStream stream = (body.Length > 4 && body[0] == 0x4F && body[1] == 0x67 && body[2] == 0x67 && body[3] == 0x53)
                ? AudioStreamOggVorbis.LoadFromBuffer(body)
                : new AudioStreamMP3 { Data = body };
            PlayStream(stream, "Web Track");
        }

        private async Task DownloadWithYtDlpAsync(string url)
        {
            if (url.Contains('"') || url.Contains(' '))
            {
                StatusChanged?.Invoke("Invalid URL format");
                return;
            }

            string baseDir = OS.HasFeature("editor")
                ? ProjectSettings.GlobalizePath("res://bin")
                : OS.GetExecutablePath().GetBaseDir().PathJoin("bin");

            string ytDlpPath = Path.Combine(baseDir, "yt-dlp.exe");
            string denoPath = Path.Combine(baseDir, "deno.exe");

            if (!File.Exists(ytDlpPath))
            {
                StatusChanged?.Invoke("Missing bin/yt-dlp.exe");
                return;
            }
            if (!File.Exists(denoPath))
            {
                StatusChanged?.Invoke("Missing bin/deno.exe");
                return;
            }

            string outTemplate = Path.Combine(_cacheDir, "current_track.%(ext)s");
            string finalMp3 = Path.Combine(_cacheDir, "current_track.mp3");

            if (File.Exists(finalMp3)) File.Delete(finalMp3);

            List<string> args = new List<string>
            {
                "-x",
                "--audio-format mp3",
                "--audio-quality 128k",
                "--no-playlist",
                "--max-filesize 25M",
                "--rm-cache-dir",
                "--no-warnings",
                "--no-simulate",
                "--encoding utf-8",
                "--print \"%(title)s\"",
                $"--js-runtimes \"deno:{denoPath}\"",
                $"--ffmpeg-location \"{baseDir}\"",
                $"-o \"{outTemplate}\"",
                $"\"{url}\""
            };

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = ytDlpPath,
                Arguments = string.Join(" ", args),
                CreateNoWindow = true,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = System.Text.Encoding.UTF8
            };

            psi.EnvironmentVariables["PYTHONUTF8"] = "1";
            psi.EnvironmentVariables["PYTHONIOENCODING"] = "utf-8";

            using Process proc = Process.Start(psi);
            if (proc == null)
            {
                StatusChanged?.Invoke("Failed to launch yt-dlp.");
                return;
            }

            Task<string> stdOutTask = proc.StandardOutput.ReadToEndAsync();
            Task<string> stdErrTask = proc.StandardError.ReadToEndAsync();
            await proc.WaitForExitAsync();

            string output = (await stdOutTask).Trim();
            string errors = await stdErrTask;

            if (proc.ExitCode != 0)
            {
                GD.PrintErr($"yt-dlp failed (code {proc.ExitCode}): {errors}");
                StatusChanged?.Invoke("Download failed. Check URL.");
                return;
            }

            if (!File.Exists(finalMp3))
            {
                StatusChanged?.Invoke("Failed to extract audio");
                return;
            }

            string trackTitle = string.IsNullOrWhiteSpace(output)
                ? "Streamed Track"
                : $"\n{output.Split('\n')[0].Trim()}";

            byte[] bytes = await File.ReadAllBytesAsync(finalMp3);
            AudioStreamMP3 mp3Stream = new AudioStreamMP3 { Data = bytes };
            PlayStream(mp3Stream, trackTitle);
        }

        private void PlayStream(AudioStream stream, string title)
        {
            _player.Stream = stream;
            _player.Play();
            TrackLoaded?.Invoke(title, TrackLength);
            StatusChanged?.Invoke($"Playing: {title}");
        }

        public void TogglePause()
        {
            if (_player.Stream == null) return;
            _player.StreamPaused = !_player.StreamPaused;
        }

        public void SeekTo(float seconds)
        {
            if (_player.Stream == null) return;
            _player.Seek(seconds);
        }

        public void SetVolume(float volume)
        {
            _player.VolumeDb = Mathf.LinearToDb(Mathf.Clamp(volume, 0.00001f, 1.0f));
        }
    }
}