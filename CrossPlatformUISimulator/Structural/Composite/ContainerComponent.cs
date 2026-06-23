using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Core.Exceptions;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Structural.Composite;

public abstract class ContainerComponent : IContainerComponent
{
    private readonly List<IUIComponent> _children = new();
    private readonly HashSet<string> _childIds = new();
    private Rectangle _boundingBox;

    public string Id { get; }
    public Rectangle BoundingBox => _boundingBox;
    public IReadOnlyList<IUIComponent> Children => _children.AsReadOnly();

    protected ContainerComponent(string id)
    {
        Id = id;
        _boundingBox = new Rectangle(0, 0, 0, 0);
    }

    public virtual void AddChild(IUIComponent child)
    {
        if (child == null)
        {
            throw new ArgumentNullException(nameof(child));
        }

        if (child == this || HasAncestor(this, child))
        {
            throw new InvalidOperationException("Cannot add child that would create a cycle");
        }

        if (!_childIds.Add(child.Id))
        {
            throw new InvalidOperationException($"Child with id '{child.Id}' already exists");
        }

        _children.Add(child);
        RecalculateBounds();
    }

    public virtual void RemoveChild(IUIComponent child)
    {
        if (_children.Remove(child))
        {
            _childIds.Remove(child.Id);
            RecalculateBounds();
        }
    }

    private bool HasAncestor(IUIComponent ancestor, IUIComponent child)
    {
        if (child == ancestor) return true;
        if (child is IContainerComponent container)
        {
            foreach (var c in container.Children)
            {
                if (HasAncestor(ancestor, c)) return true;
            }
        }
        return false;
    }

    private void RecalculateBounds()
    {
        if (_children.Count == 0)
        {
            _boundingBox = new Rectangle(0, 0, 0, 0);
            return;
        }

        var bounds = _children[0].BoundingBox;
        for (int i = 1; i < _children.Count; i++)
        {
            bounds = Rectangle.Union(bounds, _children[i].BoundingBox);
        }
        _boundingBox = bounds;
    }

    public abstract void Render(IRenderingContext ctx);

    public virtual void SetPosition(Point position)
    {
        var delta = new Point(
            position.X - _boundingBox.X,
            position.Y - _boundingBox.Y
        );

        foreach (var child in _children)
        {
            var childPos = new Point(
                child.BoundingBox.X + delta.X,
                child.BoundingBox.Y + delta.Y
            );
            child.SetPosition(childPos);
        }

        _boundingBox = new Rectangle(position.X, position.Y, _boundingBox.Width, _boundingBox.Height);
    }

    public virtual T? FindById<T>(string id) where T : class, IUIComponent
    {
        if (this is T typed && Id == id)
        {
            return typed;
        }

        foreach (var child in _children)
        {
            var result = child.FindById<T>(id);
            if (result != null)
            {
                return result;
            }
        }

        return null;
    }
}
