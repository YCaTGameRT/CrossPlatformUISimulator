using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Core.Common;

public readonly record struct Rectangle(int X, int Y, int Width, int Height)
{
    public bool Contains(Point point) => point.X >= X && point.X <= X + Width && point.Y >= Y && point.Y <= Y + Height;
    public static Rectangle Union(Rectangle a, Rectangle b) => new(
        Math.Min(a.X, b.X),
        Math.Min(a.Y, b.Y),
        Math.Max(a.X + a.Width, b.X + b.Width) - Math.Min(a.X, b.X),
        Math.Max(a.Y + a.Height, b.Y + b.Height) - Math.Min(a.Y, b.Y)
    );
}
