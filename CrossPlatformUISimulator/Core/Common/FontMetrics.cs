using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Core.Common;

public readonly record struct FontMetrics(string Name, int Size, bool Bold, bool Italic)
{
    public string DisplayName => $"{Name} {(Bold ? "Bold" : "")} {(Italic ? "Italic" : "")} {Size}pt";
}
