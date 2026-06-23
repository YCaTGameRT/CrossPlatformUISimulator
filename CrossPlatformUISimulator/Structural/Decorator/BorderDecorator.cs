using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Structural.Decorator;

public class BorderDecorator : UIComponentDecorator
{
    private readonly Color _borderColor;
    private readonly float _borderWidth;

    public BorderDecorator(IUIComponent component, Color borderColor, float borderWidth = 2.0f)
        : base(component)
    {
        _borderColor = borderColor;
        _borderWidth = borderWidth;
    }

    public override void Render(IRenderingContext ctx)
    {
        Console.WriteLine($"[Border] Drawing border around {Id} with color ({_borderColor.R},{_borderColor.G},{_borderColor.B})");
        var rect = _component.BoundingBox;
        Console.WriteLine($"[Border] Border bounds: ({rect.X - 2},{rect.Y - 2}) {rect.Width + 4}x{rect.Height + 4}");
        _component.Render(ctx);
        Console.WriteLine($"[Border] Border completed");
    }
}
