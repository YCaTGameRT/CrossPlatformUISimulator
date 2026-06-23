using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;

namespace CrossPlatformUISimulator.Structural.Composite;

public interface IContainerComponent : IUIComponent
{
    void AddChild(IUIComponent child);
    void RemoveChild(IUIComponent child);
    IReadOnlyList<IUIComponent> Children { get; }
}
