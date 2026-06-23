using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Structural.Composite;

public class DialogComponent : ContainerComponent, IDialog
{
    public string Title { get; }

    public DialogComponent(string id, string title, params IUIComponent[] children) : base(id)
    {
        Title = title;
        foreach (var child in children)
        {
            AddChild(child);
        }
        BoundingBox = new Rectangle(0, 0, 400, 300);
    }

    public override void Render(IRenderingContext ctx)
    {
        Console.WriteLine($"Rendering Dialog '{Title}'");
        Console.WriteLine($"  Bounds: ({BoundingBox.X}, {BoundingBox.Y}) {BoundingBox.Width}x{BoundingBox.Height}");
        foreach (var child in Children)
        {
            child.Render(ctx);
        }
    }
}
