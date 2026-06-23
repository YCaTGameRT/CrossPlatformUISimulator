using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Structural.Bridge;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public class CupertinoThemeFactory : IThemeFactory
{
    public IButton CreateButton() => new CupertinoButton();
    public ICheckBox CreateCheckBox() => new CupertinoCheckBox();
    public IDialogRenderer CreateDialogRenderer() => new CupertinoDialogRenderer();
    public IFontEngine CreateFontEngine() => new CupertinoFontEngine();
    public IRenderingStrategy CreateRenderingStrategy() => new CupertinoRenderingStrategy();
}
