using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Structural.Adapter;

public class LegacyGraphicsEngine
{
    public void InitializeRawContext(IntPtr windowHandle)
    {
        Console.WriteLine($"[Legacy] Initialized context for window {windowHandle}");
    }

    public void DrawNativeButton(int x, int y, int width, int height, string legacyLabel)
    {
        Console.WriteLine($"[Legacy] DrawButton at ({x},{y}) {width}x{height} Label: '{legacyLabel}'");
    }

    public void RenderTextRaster(string fontName, int size, int r, int g, int b, int x, int y, string text)
    {
        Console.WriteLine($"[Legacy] RenderText '{text}' at ({x},{y}) Font:{fontName} Size:{size} Color:({r},{g},{b})");
    }

    public void ShowModalWindow(IntPtr parent, string title, bool blockInput)
    {
        Console.WriteLine($"[Legacy] ShowModalWindow '{title}' Parent:{parent} BlockInput:{blockInput}");
    }
}
