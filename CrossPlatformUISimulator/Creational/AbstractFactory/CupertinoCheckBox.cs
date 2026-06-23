using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Structural.Composite;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public class CupertinoCheckBox : LeafComponent, ICheckBox
{
    public bool IsChecked { get; private set; }

    public CupertinoCheckBox(string id = "CupertinoCheckBox") : base(id)
    {
        BoundingBox = new Rectangle(0, 0, 110, 34);
    }

    public void Toggle()
    {
        IsChecked = !IsChecked;
        Console.WriteLine($"[Cupertino] CheckBox {Id} toggled. IsChecked: {IsChecked}");
    }

    public override void Render(IRenderingContext ctx)
    {
        Console.WriteLine($"[Cupertino] Rendering CheckBox {Id} at ({BoundingBox.X}, {BoundingBox.Y})");
    }
}
