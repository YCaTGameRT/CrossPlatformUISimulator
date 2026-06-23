using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Structural.Composite;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public class FluentCheckBox : LeafComponent, ICheckBox
{
    public bool IsChecked { get; private set; }

    public FluentCheckBox(string id = "FluentCheckBox") : base(id)
    {
        BoundingBox = new Rectangle(0, 0, 100, 30);
    }

    public void Toggle()
    {
        IsChecked = !IsChecked;
        Console.WriteLine($"[Fluent] CheckBox {Id} toggled. IsChecked: {IsChecked}");
    }

    public override void Render(IRenderingContext ctx)
    {
        Console.WriteLine($"[Fluent] Rendering CheckBox {Id} at ({BoundingBox.X}, {BoundingBox.Y})");
    }
}
