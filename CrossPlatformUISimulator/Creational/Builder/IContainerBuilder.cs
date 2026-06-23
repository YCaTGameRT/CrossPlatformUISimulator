using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;

namespace CrossPlatformUISimulator.Creational.Builder;

public interface IContainerBuilder
{
    IContainerBuilder SetTitle(string title);
    IContainerBuilder AddButton(WidgetConfig config);
    IContainerBuilder SetIcon(string iconPath);
    IContainerBuilder ConfigureTheme(IThemeFactory theme);
    IContainerBuilder AddCustomWidget(IWidget widget);
    IDialog Build();
}
