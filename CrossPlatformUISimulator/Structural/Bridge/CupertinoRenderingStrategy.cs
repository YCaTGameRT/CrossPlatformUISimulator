using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Common;

namespace CrossPlatformUISimulator.Structural.Bridge;

public class CupertinoRenderingStrategy : IRenderingStrategy
{
    public void DrawBackground(Rectangle rect, Color fill)
    {
        Console.WriteLine($"[Cupertino] DrawBackground at ({rect.X},{rect.Y}) {rect.Width}x{rect.Height} Color({fill.R},{fill.G},{fill.B})");
    }

    public void DrawBorder(Rectangle rect, Color stroke, float thickness)
    {
        Console.WriteLine($"[Cupertino] DrawBorder at ({rect.X},{rect.Y}) {rect.Width}x{rect.Height} Color({stroke.R},{stroke.G},{stroke.B}) Thickness:{thickness}");
    }

    public void DrawText(string text, FontMetrics font, Point position, Color color)
    {
        Console.WriteLine($"[Cupertino] DrawText '{text}' at ({position.X},{position.Y}) Font:{font.DisplayName} Color({color.R},{color.G},{color.B})");
    }

    public bool HitTest(Rectangle bounds, Point cursor)
    {
        return bounds.Contains(cursor);
    }

    public void DisposeResources()
    {
        Console.WriteLine("[Cupertino] Resources disposed");
    }
}
