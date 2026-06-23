using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;

namespace CrossPlatformUISimulator.Creational.Builder;

public class MultiChoiceDialogDirector
{
    public IDialog CreateMultiChoiceDialog(IContainerBuilder builder, IThemeFactory themeFactory)
    {
        return builder
            .ConfigureTheme(themeFactory)
            .SetTitle("Please select an option")
            .AddButton(new WidgetConfig { Id = "btn1", Type = WidgetType.Button })
            .AddButton(new WidgetConfig { Id = "btn2", Type = WidgetType.Button })
            .AddButton(new WidgetConfig { Id = "btn3", Type = WidgetType.Button })
            .AddButton(new WidgetConfig { Id = "btn4", Type = WidgetType.Button })
            .AddButton(new WidgetConfig { Id = "btn5", Type = WidgetType.Button })
            .Build();
    }
}
