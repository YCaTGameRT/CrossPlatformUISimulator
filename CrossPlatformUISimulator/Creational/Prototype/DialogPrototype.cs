using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Structural.Composite;

namespace CrossPlatformUISimulator.Creational.Prototype;

public class DialogPrototype : IPrototypical<DialogComponent>
{
    private readonly DialogComponent _original;

    public DialogPrototype(DialogComponent original)
    {
        _original = original;
    }

    public DialogComponent Clone()
    {
        var clone = new DialogComponent(
            $"{_original.Id}_clone",
            _original.Title,
            _original.Children.ToArray()
        );

        foreach (var child in _original.Children)
        {
            if (child is IPrototypical<IUIComponent> prototypical)
            {
                clone.AddChild(prototypical.Clone());
            }
            else
            {
                clone.AddChild(child);
            }
        }

        clone.SetPosition(new Point(_original.BoundingBox.X + 10, _original.BoundingBox.Y + 10));
        return clone;
    }
}
