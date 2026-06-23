using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public class FluentDialogRenderer : IDialogRenderer
{
    public void RenderDialog(IDialog dialog)
    {
        Console.WriteLine($"[Fluent] Rendering Dialog: {dialog.Title}");
        foreach (var child in dialog.Children)
        {
            child.Render(new RenderingContext());
        }
    }
}

public class RenderingContext : IRenderingContext
{
    public object NativeContext => this;
}
