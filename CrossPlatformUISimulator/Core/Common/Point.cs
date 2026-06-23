using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Core.Common;

public readonly record struct Point(int X, int Y)
{
    public static Point Zero => new(0, 0);
    public Point Add(Point other) => new(X + other.X, Y + other.Y);
    public Point Subtract(Point other) => new(X - other.X, Y - other.Y);
}
