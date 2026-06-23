using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Common;

namespace CrossPlatformUISimulator.Structural.Bridge;

public interface IRenderingStrategy
{
    void DrawBackground(Rectangle rect, Color fill);
    void DrawBorder(Rectangle rect, Color stroke, float thickness);
    void DrawText(string text, FontMetrics font, Point position, Color color);
    bool HitTest(Rectangle bounds, Point cursor);
    void DisposeResources();
}
