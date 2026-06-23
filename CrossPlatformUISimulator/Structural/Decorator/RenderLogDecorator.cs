using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using CrossPlatformUISimulator.Infrastructure.Singleton;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Structural.Decorator;

public class RenderLogDecorator : UIComponentDecorator
{
    public RenderLogDecorator(IUIComponent component) : base(component)
    {
    }

    public override void Render(IRenderingContext ctx)
    {
        var start = DateTime.UtcNow;
        Console.WriteLine($"[RenderLog] Starting render of {Id} at {start:T}");

        _component.Render(ctx);

        var duration = DateTime.UtcNow - start;
        Console.WriteLine($"[RenderLog] Render of {Id} completed in {duration.TotalMilliseconds:F2}ms");

        ApplicationTelemetrySingleton.Instance.LogOperation("Render", Id, duration);
    }
}
