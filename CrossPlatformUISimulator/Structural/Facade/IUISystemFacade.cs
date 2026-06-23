using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using CrossPlatformUISimulator.Structural.Composite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Structural.Facade;

public interface IUISystemFacade
{
    IContainerComponent CreateDialog(string title, ThemeType theme);
    void ApplyGlobalTheme(ThemeType theme);
    void RenderAllToContext(IRenderingContext ctx);
    void LogCurrentMetrics();
    IUIComponent? FindComponent(string id);
}
