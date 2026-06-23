using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Structural.Composite;

public class ButtonComponent : LeafComponent, IButton
{
    private bool _isPressed;
    private string _text;

    public ButtonComponent(string id, string text = "Button") : base(id)
    {
        _text = text;
        BoundingBox = new Rectangle(0, 0, 100, 30);
    }

    public void Click()
    {
        _isPressed = !_isPressed;
    }

    public override void Render(IRenderingContext ctx)
    {
        Console.WriteLine($"Rendering Button '{_text}' at ({BoundingBox.X}, {BoundingBox.Y})");
    }
}
