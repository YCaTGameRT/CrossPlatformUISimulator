using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Structural.Composite;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public class CupertinoButton : LeafComponent, IButton
{
    private bool _isPressed;

    public CupertinoButton(string id = "CupertinoButton") : base(id)
    {
        BoundingBox = new Rectangle(0, 0, 130, 44);
    }

    public void Click()
    {
        _isPressed = !_isPressed;
        Console.WriteLine($"[Cupertino] Button {Id} clicked. Pressed: {_isPressed}");
    }

    public override void Render(IRenderingContext ctx)
    {
        Console.WriteLine($"[Cupertino] Rendering Button {Id} at ({BoundingBox.X}, {BoundingBox.Y})");
    }
}
