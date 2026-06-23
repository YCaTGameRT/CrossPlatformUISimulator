using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public class FluentFontEngine : IFontEngine
{
    public FontMetrics GetFontMetrics(string fontName)
    {
        return fontName switch
        {
            "Segoe UI" => new FontMetrics("Segoe UI", 12, false, false),
            "Segoe UI Bold" => new FontMetrics("Segoe UI", 12, true, false),
            _ => new FontMetrics("Segoe UI", 12, false, false)
        };
    }
}
