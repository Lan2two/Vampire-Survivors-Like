#if TOOLS
using Godot;
using System.IO;

[Tool]
public partial class CopyBinPlugin : EditorPlugin
{
    private BinExportPlugin _exportPlugin;

    public override void _EnterTree()
    {
        _exportPlugin = new BinExportPlugin();
        AddExportPlugin(_exportPlugin);
    }

    public override void _ExitTree()
    {
        RemoveExportPlugin(_exportPlugin);
    }
}

[Tool]
public partial class BinExportPlugin : EditorExportPlugin
{
    private string _exportPath;
    public override string _GetName() => "CopyBinFolder";
    public override void _ExportBegin(string[] features, bool isDebug, string path, uint flags)
    {
        _exportPath = path;
    }

    public override void _ExportEnd()
    {
        if (string.IsNullOrEmpty(_exportPath)) return;

        string exportDir = Path.GetDirectoryName(ProjectSettings.GlobalizePath(_exportPath));
        string sourceBin = ProjectSettings.GlobalizePath("res://bin");
        string destBin = Path.Combine(exportDir, "bin");

        if (!Directory.Exists(sourceBin)) return;

        Directory.CreateDirectory(destBin);
        foreach (string file in Directory.GetFiles(sourceBin))
        {
            string fileName = Path.GetFileName(file);
            if (fileName == ".gdignore") continue;
            File.Copy(file, Path.Combine(destBin, fileName), overwrite: true);
        }

        GD.Print($"Copied bin/ tools to {destBin}");
    }
}
#endif