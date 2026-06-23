using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Common;

namespace CrossPlatformUISimulator.Structural.Flyweight;

public sealed record UIStyleFlyweight : IUIStyleFlyweight
{
    public Guid StyleId { get; }
    public FontMetrics Font { get; }
    public ColorPalette Palette { get; }
    public byte[]? IconBytes { get; }

    public UIStyleFlyweight(Guid styleId, FontMetrics font, ColorPalette palette, byte[]? iconBytes = null)
    {
        StyleId = styleId;
        Font = font;
        Palette = palette;
        IconBytes = iconBytes;
    }
}
