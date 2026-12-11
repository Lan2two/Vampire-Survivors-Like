namespace SurvivorsGame
{
    using Godot;

    public static class NodeExtensions
    {
        public static Player GetPlayer(this Node node)
        {
            for (Node current = node; GodotObject.IsInstanceValid(current); current = current.GetParent())
            {
                if (current is Player player)
                {
                    return player;
                }
            }

            if (!GodotObject.IsInstanceValid(node) || !node.IsInsideTree())
            {
                return null;
            }

            SceneTree tree = node.GetTree();
            return tree.GetFirstNodeInGroup("player") as Player;
        }

        public static string GetActionKeyName(this Node node, string actionName)
        {
            Godot.Collections.Array<InputEvent> events = InputMap.ActionGetEvents(actionName);
            if (events.Count > 0)
            {
                return events[0].AsText().Replace(" - Physical", "").Capitalize();
            }
            else
            {
                return "";
            }
        }

        public static T GetComponent<T>(this Node root) where T : Node
        {
            int count = root.GetChildCount();
            for (int i = 0; i < count; i++)
            {
                if (root.GetChild(i) is T component)
                {
                    return component;
                }
            }
            return null;
        }

        public static void PopTween(this Control control, ref Tween tween, bool state = true)
        {
            if (tween != null && GodotObject.IsInstanceValid(tween))
            {
                tween.Kill();
            }

            float duration = 0.11f;
            tween = control.CreateTween().SetParallel(true);

            if (state)
            {
                if (!control.Visible)
                {
                    control.Scale = new Vector2(0.90f, 0.90f);
                    control.Modulate = new Color(control.Modulate, 0f);
                    control.Visible = true;
                }
                tween.TweenProperty(control, new NodePath(Control.PropertyName.Scale.ToString()), Vector2.One, duration)
                    .SetTrans(Tween.TransitionType.Back)
                    .SetEase(Tween.EaseType.Out);
                tween.TweenProperty(control, new NodePath(CanvasItem.PropertyName.Modulate.ToString()), Colors.White, duration * 0.95f);
            }
            else
            {
                tween.TweenProperty(control, new NodePath(Control.PropertyName.Scale.ToString()), new Vector2(0.92f, 0.92f), duration)
                    .SetTrans(Tween.TransitionType.Cubic)
                    .SetEase(Tween.EaseType.In);
                tween.TweenProperty(control, new NodePath(CanvasItem.PropertyName.Modulate.ToString()), new Color(control.Modulate, 0f), duration * 0.95f)
                    .From(Colors.White);

                tween.Chain().TweenCallback(Callable.From(() => control.Visible = false));
            }
        }
    }
}
