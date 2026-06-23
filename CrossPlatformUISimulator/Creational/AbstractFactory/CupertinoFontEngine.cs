using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public class CupertinoFontEngine : IFontEngine
{
    public FontMetrics GetFontMetrics(string fontName)
    {
        return fontName switch
        {
            "SF Pro" => new FontMetrics("SF Pro", 13, false, false),
            "SF Pro Bold" => new FontMetrics("SF Pro", 13, true, false),
            _ => new FontMetrics("SF Pro", 13, false, false)
        };
    }
}
