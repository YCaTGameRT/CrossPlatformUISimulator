using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Structural.Composite;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public class FluentButton : LeafComponent, IButton
{
    private bool _isPressed;

    public FluentButton(string id = "FluentButton") : base(id)
    {
        BoundingBox = new Rectangle(0, 0, 120, 40);
    }

    public void Click()
    {
        _isPressed = !_isPressed;
        Console.WriteLine($"[Fluent] Button {Id} clicked. Pressed: {_isPressed}");
    }

    public override void Render(IRenderingContext ctx)
    {
        Console.WriteLine($"[Fluent] Rendering Button {Id} at ({BoundingBox.X}, {BoundingBox.Y})");
    }
}
