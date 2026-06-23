using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Structural.Composite;

public class PanelComponent : ContainerComponent
{
    private string _title;

    public PanelComponent(string id, string title = "Panel") : base(id)
    {
        _title = title;
    }

    public override void Render(IRenderingContext ctx)
    {
        Console.WriteLine($"Rendering Panel '{_title}' at ({BoundingBox.X}, {BoundingBox.Y})");
        foreach (var child in Children)
        {
            child.Render(ctx);
        }
    }
}
