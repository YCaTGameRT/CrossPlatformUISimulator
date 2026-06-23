using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Structural.Bridge;

namespace CrossPlatformUISimulator.Structural.Adapter;

public class LegacyGraphicsAdapter : IRenderingStrategy
{
    private readonly LegacyGraphicsEngine _legacyEngine;
    private IntPtr _windowHandle;

    public LegacyGraphicsAdapter(LegacyGraphicsEngine engine, IntPtr windowHandle)
    {
        _legacyEngine = engine;
        _windowHandle = windowHandle;
        _legacyEngine.InitializeRawContext(windowHandle);
    }

    public void DrawBackground(Rectangle rect, Color fill)
    {
        _legacyEngine.RenderTextRaster("Arial", 12, fill.R, fill.G, fill.B, rect.X, rect.Y, "█");
    }

    public void DrawBorder(Rectangle rect, Color stroke, float thickness)
    {
        _legacyEngine.RenderTextRaster("Arial", 12, stroke.R, stroke.G, stroke.B, rect.X, rect.Y, "▄");
    }

    public void DrawText(string text, FontMetrics font, Point position, Color color)
    {
        _legacyEngine.RenderTextRaster(
            font.Name,
            font.Size,
            color.R, color.G, color.B,
            position.X, position.Y,
            text
        );
    }

    public bool HitTest(Rectangle bounds, Point cursor)
    {
        return bounds.Contains(cursor);
    }

    public void DisposeResources()
    {
        Console.WriteLine("[LegacyAdapter] Resources disposed");
    }
}
