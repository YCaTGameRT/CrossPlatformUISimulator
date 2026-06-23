using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;

namespace CrossPlatformUISimulator.Creational.Builder;

public class ErrorDialogDirector
{
    public IDialog CreateErrorDialog(IContainerBuilder builder, IThemeFactory themeFactory)
    {
        return builder
            .ConfigureTheme(themeFactory)
            .SetTitle("Error")
            .SetIcon("error_icon.png")
            .AddButton(new WidgetConfig { Id = "ok_btn", Type = WidgetType.Button })
            .Build();
    }
}
