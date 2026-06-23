using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Structural.Composite;

namespace CrossPlatformUISimulator.Creational.FactoryMethod;

public class DebugWidgetFactory : IWidgetFactory
{
    public IWidget CreateWidget(WidgetConfig config)
    {
        var widget = config.Type switch
        {
            WidgetType.Button => new ButtonComponent(config.Id),
            WidgetType.TextBox => new TextBoxComponent(config.Id),
            WidgetType.Panel => new PanelComponent(config.Id),
            WidgetType.Slider => new SliderComponent(config.Id),
            _ => throw new NotSupportedException($"Widget type '{config.Type}' not supported.")
        };
        return new DebugWidgetWrapper(widget);
    }
}

public class DebugWidgetWrapper : IWidget
{
    private readonly IWidget _inner;
    public string Id => _inner.Id;
    public Rectangle BoundingBox => _inner.BoundingBox;

    public DebugWidgetWrapper(IWidget inner) => _inner = inner;

    public void Render(IRenderingContext ctx)
    {
        Console.WriteLine($"[DEBUG] Rendering {Id}");
        _inner.Render(ctx);
        Console.WriteLine($"[DEBUG] Rendering {Id} completed");
    }

    public void SetPosition(Point position)
    {
        Console.WriteLine($"[DEBUG] Setting position of {Id} to ({position.X}, {position.Y})");
        _inner.SetPosition(position);
    }

    public T? FindById<T>(string id) where T : class, IUIComponent => _inner.FindById<T>(id);
}
