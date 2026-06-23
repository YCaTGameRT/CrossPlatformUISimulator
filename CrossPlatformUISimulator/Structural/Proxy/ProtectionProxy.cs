using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Structural.Proxy;

public class ProtectionProxy : ILazyComponentProxy
{
    private readonly IUIComponent _realSubject;
    private bool _isLocked;
    private readonly object _lock = new();

    public ProtectionProxy(IUIComponent realSubject)
    {
        _realSubject = realSubject;
    }

    public bool IsMaterialized => true;
    public string Id => _realSubject.Id;
    public Rectangle BoundingBox => _realSubject.BoundingBox;

    public void LockComponent()
    {
        lock (_lock)
        {
            _isLocked = true;
            Console.WriteLine($"[ProtectionProxy] Component {Id} locked");
        }
    }

    public void UnlockComponent()
    {
        lock (_lock)
        {
            _isLocked = false;
            Console.WriteLine($"[ProtectionProxy] Component {Id} unlocked");
        }
    }

    public void Materialize()
    {
    }

    public IUIComponent GetRealSubject() => _realSubject;

    public void Render(IRenderingContext ctx)
    {
        _realSubject.Render(ctx);
    }

    public void SetPosition(Point position)
    {
        lock (_lock)
        {
            if (_isLocked)
            {
                throw new InvalidOperationException($"Cannot modify locked component {Id}");
            }
            _realSubject.SetPosition(position);
        }
    }

    public T? FindById<T>(string id) where T : class, IUIComponent
    {
        return _realSubject.FindById<T>(id);
    }
}
