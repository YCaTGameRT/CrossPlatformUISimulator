using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Structural.Composite;

public abstract class LeafComponent : IUIComponent
{
    public string Id { get; }
    public Rectangle BoundingBox { get; protected set; }

    protected LeafComponent(string id)
    {
        Id = id;
        BoundingBox = new Rectangle(0, 0, 0, 0);
    }

    public abstract void Render(IRenderingContext ctx);

    public virtual void SetPosition(Point position)
    {
        BoundingBox = new Rectangle(position.X, position.Y, BoundingBox.Width, BoundingBox.Height);
    }

    public virtual T? FindById<T>(string id) where T : class, IUIComponent
    {
        if (this is T typed && Id == id)
        {
            return typed;
        }
        return null;
    }
}
