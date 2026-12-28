namespace SurvivorsGame
{
    using Godot;

    public static class CarouselLayout
    {
        public static Vector2 WraparoundTarget(int index, int selected, int count, bool horizontal,
            float radius, float wraparoundWidth, Vector2 childSize)
        {
            float maxIndexRange = Mathf.Max(1.0f, count / 2.0f);
            float clampedDiff = Mathf.Clamp((index - selected) / maxIndexRange, -1.0f, 1.0f);
            float angle = clampedDiff * Mathf.Pi;

            Vector2 position = horizontal
                ? new Vector2(Mathf.Sin(angle) * radius, -Mathf.Cos(angle) * wraparoundWidth)
                : new Vector2(-Mathf.Cos(angle) * wraparoundWidth, Mathf.Sin(angle) * radius);

            return position - (childSize / 2.0f);
        }

        public static Vector2 LinearTarget(bool horizontal, float spacing, Vector2 childSize, ref float offset)
        {
            Vector2 position;
            if (horizontal)
            {
                position = new Vector2(offset, -childSize.Y / 2.0f);
                offset += childSize.X + spacing;
            }
            else
            {
                position = new Vector2(-childSize.X / 2.0f, offset);
                offset += childSize.Y + spacing;
            }
            return position;
        }

        public static Vector2 CenteringOffset(bool horizontal, Control selected)
        {
            return horizontal
                ? new Vector2(-(selected.Position.X + (selected.Size.X / 2.0f)), 0.0f)
                : new Vector2(0.0f, -(selected.Position.Y + (selected.Size.Y / 2.0f)));
        }

        public static void ApplyVisuals(Control child, int index, int selected,
            float selectedScale, float unselectedScale, float scaleStrength, float scaleMin,
            float opacityStrength, float smoothing, float dt)
        {
            float distance = Mathf.Abs(index - selected);
            float blend = smoothing * dt;

            float targetScaleVal = selectedScale;
            if (distance > 0f)
            {
                float floor = Mathf.Min(scaleMin, unselectedScale);
                targetScaleVal = Mathf.Clamp(unselectedScale - ((distance - 1f) * 0.2f * scaleStrength), floor, unselectedScale);
            }
            child.Scale = child.Scale.Lerp(new Vector2(targetScaleVal, targetScaleVal), blend);

            float targetAlpha = Mathf.Clamp(1.0f - (distance * 0.3f * opacityStrength), 0.0f, 1.0f);
            Color modulate = child.Modulate;
            modulate.A = Mathf.Lerp(modulate.A, targetAlpha, blend);
            child.Modulate = modulate;

            if (index == selected)
            {
                child.ZIndex = 1;
                child.MouseFilter = Control.MouseFilterEnum.Stop;
                if (child.FocusMode == Control.FocusModeEnum.None)
                {
                    child.FocusMode = Control.FocusModeEnum.All;
                }
            }
            else
            {
                child.ZIndex = -Mathf.RoundToInt(distance);
                child.MouseFilter = Control.MouseFilterEnum.Ignore;
                child.FocusMode = Control.FocusModeEnum.None;
            }
        }
    }
}