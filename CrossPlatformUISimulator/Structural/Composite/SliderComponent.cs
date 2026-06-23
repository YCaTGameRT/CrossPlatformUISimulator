using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Structural.Composite;

public class SliderComponent : LeafComponent
{
    private int _value;
    private int _minValue;
    private int _maxValue;

    public SliderComponent(string id, int min = 0, int max = 100, int initial = 50) : base(id)
    {
        _minValue = min;
        _maxValue = max;
        _value = initial;
        BoundingBox = new Rectangle(0, 0, 200, 30);
    }

    public override void Render(IRenderingContext ctx)
    {
        Console.WriteLine($"Rendering Slider '{Id}' value: {_value} at ({BoundingBox.X}, {BoundingBox.Y})");
    }
}
