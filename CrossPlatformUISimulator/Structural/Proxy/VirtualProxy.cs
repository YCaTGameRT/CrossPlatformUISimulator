using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using CrossPlatformUISimulator.Creational.FactoryMethod;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Structural.Proxy;

public class VirtualProxy : ILazyComponentProxy
{
    private readonly IWidgetFactory _factory;
    private readonly WidgetConfig _config;
    private IUIComponent? _realSubject;
    private Rectangle _boundingBox;
    private readonly object _lock = new();

    public VirtualProxy(IWidgetFactory factory, WidgetConfig config)
    {
        _factory = factory;
        _config = config;
        _boundingBox = new Rectangle(0, 0, 0, 0);
    }

    public bool IsMaterialized => _realSubject != null;
    public string Id => _config.Id;
    public Rectangle BoundingBox => _realSubject?.BoundingBox ?? _boundingBox;

    public void Materialize()
    {
        if (_realSubject != null) return;

        lock (_lock)
        {
            if (_realSubject != null) return;

            var widget = _factory.CreateWidget(_config);
            _realSubject = widget;

            if (_boundingBox.X != 0 || _boundingBox.Y != 0)
            {
                _realSubject.SetPosition(new Point(_boundingBox.X, _boundingBox.Y));
            }
        }
    }

    public IUIComponent GetRealSubject()
    {
        Materialize();
        return _realSubject!;
    }

    public void Render(IRenderingContext ctx)
    {
        if (_realSubject == null)
        {
            Console.WriteLine($"[VirtualProxy] Lazy rendering of {Id} - materializing");
            Materialize();
        }
        _realSubject!.Render(ctx);
    }

    public void SetPosition(Point position)
    {
        if (_realSubject != null)
        {
            _realSubject.SetPosition(position);
        }
        else
        {
            _boundingBox = new Rectangle(position.X, position.Y, _boundingBox.Width, _boundingBox.Height);
        }
    }

    public T? FindById<T>(string id) where T : class, IUIComponent
    {
        if (!IsMaterialized)
        {
            Materialize();
        }
        return _realSubject?.FindById<T>(id);
    }
}
