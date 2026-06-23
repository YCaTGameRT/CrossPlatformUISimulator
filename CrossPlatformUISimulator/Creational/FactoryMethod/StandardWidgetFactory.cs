using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Structural.Composite;

namespace CrossPlatformUISimulator.Creational.FactoryMethod;

public class StandardWidgetFactory : IWidgetFactory
{
    public IWidget CreateWidget(WidgetConfig config)
    {
        return config.Type switch
        {
            WidgetType.Button => new ButtonComponent(config.Id),
            WidgetType.TextBox => new TextBoxComponent(config.Id),
            WidgetType.Panel => new PanelComponent(config.Id),
            WidgetType.Slider => new SliderComponent(config.Id),
            _ => throw new NotSupportedException($"Widget type '{config.Type}' not supported.")
        };
    }
}
