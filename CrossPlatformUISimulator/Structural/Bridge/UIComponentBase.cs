using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using CrossPlatformUISimulator.Structural.Composite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Structural.Bridge;

public abstract class UIComponentBase : ContainerComponent
{
    protected IRenderingStrategy _renderingStrategy;

    protected UIComponentBase(string id, IRenderingStrategy strategy) : base(id)
    {
        _renderingStrategy = strategy;
    }

    public void SwitchRenderingStrategy(IRenderingStrategy newStrategy)
    {
        if (newStrategy == null)
        {
            throw new ArgumentNullException(nameof(newStrategy));
        }
        _renderingStrategy.DisposeResources();
        _renderingStrategy = newStrategy;
    }

    public override void Render(IRenderingContext ctx)
    {
        _renderingStrategy.DrawBackground(BoundingBox, Color.White);
        _renderingStrategy.DrawBorder(BoundingBox, Color.Black, 1.0f);
        base.Render(ctx);
    }
}
