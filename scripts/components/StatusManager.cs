namespace SurvivorsGame
{
    using Godot;
    using Godot.Collections;

    [GlobalClass]
    public partial class StatusManager : Node
    {
        [Export] private Node Root { get; set; }
        [Export] private Array<StatusEffect> StartingStatuses { get; set; } = new();
        public readonly Array<StatusEffect> ActiveStatuses = new();

        public override void _Ready()
        {
            if (Root == null)
            {
                GD.PrintErr("Root node not assigned in StatusManager");
            }
            SetProcess(false);
            if (StartingStatuses.Count != 0)
            {
                foreach (StatusEffect status in StartingStatuses)
                {
                    ApplyStatus(status);
                }
            }
        }

        public override void _Process(double delta)
        {
            for (int i = ActiveStatuses.Count - 1; i >= 0; i--)
            {
                StatusEffect status = ActiveStatuses[i];
                if (status.Update(delta, Root))
                {
                    RemoveStatus(status);
                }
            }
        }

        public void ApplyStatus(StatusEffect status)
        {
            if (status == null || Root == null) return;

            if (!status.IsStackable)
            {
                foreach (StatusEffect active in ActiveStatuses)
                {
                    if (!string.IsNullOrEmpty(status.ResourcePath) && active.ResourcePath == status.ResourcePath)
                    {
                        return;
                    }
                }
            }

            StatusEffect instance = (StatusEffect)status.Duplicate();
            instance.Initialize();
            ActiveStatuses.Add(instance);
            SetProcess(true);
            instance.OnInflict(Root);
        }

        public void ClearAll()
        {
            for (int i = ActiveStatuses.Count - 1; i >= 0; i--)
            {
                StatusEffect status = ActiveStatuses[i];
                ActiveStatuses.RemoveAt(i);
                status.OnClear(Root);
            }
            SetProcess(false);
        }

        public void RemoveStatus(StatusEffect status)
        {
            if (ActiveStatuses.Remove(status))
            {
                status.OnExpire(Root);
                if (ActiveStatuses.Count == 0)
                {
                    SetProcess(false);
                }
            }
        }
    }
}
