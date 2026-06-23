using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Structural.Bridge;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public interface IThemeFactory
{
    IButton CreateButton();
    ICheckBox CreateCheckBox();
    IDialogRenderer CreateDialogRenderer();
    IFontEngine CreateFontEngine();
    IRenderingStrategy CreateRenderingStrategy();
}
