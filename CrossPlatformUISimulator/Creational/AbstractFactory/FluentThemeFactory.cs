using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Structural.Bridge;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public class FluentThemeFactory : IThemeFactory
{
    public IButton CreateButton() => new FluentButton();
    public ICheckBox CreateCheckBox() => new FluentCheckBox();
    public IDialogRenderer CreateDialogRenderer() => new FluentDialogRenderer();
    public IFontEngine CreateFontEngine() => new FluentFontEngine();
    public IRenderingStrategy CreateRenderingStrategy() => new FluentRenderingStrategy();
}
