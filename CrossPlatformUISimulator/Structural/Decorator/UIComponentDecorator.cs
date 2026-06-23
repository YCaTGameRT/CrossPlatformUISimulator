using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Structural.Decorator;

public abstract class UIComponentDecorator : IUIComponent
{
    protected readonly IUIComponent _component;

    protected UIComponentDecorator(IUIComponent component)
    {
        _component = component;
    }

    public virtual string Id => _component.Id;
    public virtual Rectangle BoundingBox => _component.BoundingBox;

    public virtual void Render(IRenderingContext ctx)
    {
        _component.Render(ctx);
    }

    public virtual void SetPosition(Point position)
    {
        _component.SetPosition(position);
    }

    public virtual T? FindById<T>(string id) where T : class, IUIComponent
    {
        return _component.FindById<T>(id);
    }
}
