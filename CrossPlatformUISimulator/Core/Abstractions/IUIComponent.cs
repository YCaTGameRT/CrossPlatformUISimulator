using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Core.Abstractions;

public interface IUIComponent
{
    string Id { get; }
    Rectangle BoundingBox { get; }
    void Render(IRenderingContext ctx);
    void SetPosition(Point position);
    T? FindById<T>(string id) where T : class, IUIComponent;
}
