// ColourWheel.cs - a hue / saturation colour wheel for the Brush tab (UI Toolkit, no game types).

using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace KyColoredCrystal.Ui;

/// <summary>
///     A round colour wheel: the angle is the hue (red at the top, clockwise), the distance from the centre is the
///     saturation. The picture is made once as a texture. Dragging picks a colour (Picked gets it); SetColor moves the
///     marker without calling Picked, so the sliders and the wheel stay in step. The brightness is not on the wheel: a
///     pick keeps the brightness of the colour that was set last.
/// </summary>
internal sealed class ColourWheel
{
    private const int Pixels = 256;
    private const float Size = 230f;
    private const float MarkerSize = 16f;
    private const float MinBrightness = 0.05f;
    private const float TwoPi = Mathf.PI * 2f;
    private readonly VisualElement _marker;
    private float _value = 1f;

    internal ColourWheel(Action<Color> picked)
    {
        Picked = picked ?? (_ => { });
        Root = new VisualElement();
        Root.style.width = Size;
        Root.style.height = Size;
        Root.style.flexShrink = 0;
        Root.style.marginTop = 8;
        Root.style.marginBottom = 8;
        Root.style.backgroundImage = new StyleBackground(Texture());
        _marker = new VisualElement { pickingMode = PickingMode.Ignore };
        _marker.style.position = Position.Absolute;
        _marker.style.width = MarkerSize;
        _marker.style.height = MarkerSize;
        _marker.style.borderTopLeftRadius = MarkerSize / 2f;
        _marker.style.borderTopRightRadius = MarkerSize / 2f;
        _marker.style.borderBottomLeftRadius = MarkerSize / 2f;
        _marker.style.borderBottomRightRadius = MarkerSize / 2f;
        _marker.style.borderTopWidth = 2f;
        _marker.style.borderBottomWidth = 2f;
        _marker.style.borderLeftWidth = 2f;
        _marker.style.borderRightWidth = 2f;
        _marker.style.borderTopColor = Color.white;
        _marker.style.borderBottomColor = Color.white;
        _marker.style.borderLeftColor = Color.white;
        _marker.style.borderRightColor = Color.white;
        Root.Add(_marker);
        Root.RegisterCallback<PointerDownEvent>(e =>
        {
            if (e.button == 0)
            {
                Root.CapturePointer(e.pointerId);
                Pick(e.localPosition);
            }
        });
        Root.RegisterCallback<PointerMoveEvent>(e =>
        {
            if (Root.HasPointerCapture(e.pointerId))
            {
                Pick(e.localPosition);
            }
        });
        Root.RegisterCallback<PointerUpEvent>(e => Root.ReleasePointer(e.pointerId));
        Place(0f, 0f);
    }

    internal VisualElement Root { get; }

    /// Called with the picked colour (brightness as last set) for every drag move made by the user.
    internal Action<Color> Picked { get; }

    /// Moves the marker to the colour (and remembers its brightness). No Picked call.
    internal void SetColor(Color color)
    {
        Color.RGBToHSV(color, out float hue, out float saturation, out float value);
        _value = Mathf.Max(value, MinBrightness);
        Place(hue, saturation);
    }

    private void Pick(Vector2 local)
    {
        float radius = Size / 2f;
        float dx = local.x - radius;
        float dy = radius - local.y;
        float distance = Mathf.Min(Mathf.Sqrt(dx * dx + dy * dy), radius);
        float hue = Mathf.Repeat(Mathf.Atan2(dx, dy) / TwoPi, 1f);
        float saturation = distance / radius;
        Place(hue, saturation);
        Picked(Color.HSVToRGB(hue, saturation, _value));
    }

    private void Place(float hue, float saturation)
    {
        float radius = Size / 2f;
        float angle = hue * TwoPi;
        _marker.style.left = radius + Mathf.Sin(angle) * saturation * radius - MarkerSize / 2f;
        _marker.style.top = radius - Mathf.Cos(angle) * saturation * radius - MarkerSize / 2f;
    }

    private static Texture2D Texture()
    {
        var texture = new Texture2D(Pixels, Pixels, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        float radius = Pixels / 2f;
        var pixels = new Color32[Pixels * Pixels];
        for (int y = 0; y < Pixels; y++)
        {
            for (int x = 0; x < Pixels; x++)
            {
                float dx = x + 0.5f - radius;
                float dy = y + 0.5f - radius;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                float hue = Mathf.Repeat(Mathf.Atan2(dx, dy) / TwoPi, 1f);
                var color = Color.HSVToRGB(hue, Mathf.Min(distance / radius, 1f), 1f);
                color.a = Mathf.Clamp01(radius - distance);
                pixels[y * Pixels + x] = color;
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        return texture;
    }
}
