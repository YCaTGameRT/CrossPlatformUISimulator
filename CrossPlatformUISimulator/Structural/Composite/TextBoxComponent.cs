using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Structural.Composite;

public class TextBoxComponent : LeafComponent
{
    private string _text;

    public TextBoxComponent(string id, string text = "") : base(id)
    {
        _text = text;
        BoundingBox = new Rectangle(0, 0, 150, 30);
    }

    public override void Render(IRenderingContext ctx)
    {
        Console.WriteLine($"Rendering TextBox '{_text}' at ({BoundingBox.X}, {BoundingBox.Y})");
    }
}
