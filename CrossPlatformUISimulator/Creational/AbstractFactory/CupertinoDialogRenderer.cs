using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;

namespace CrossPlatformUISimulator.Creational.AbstractFactory;

public class CupertinoDialogRenderer : IDialogRenderer
{
    public void RenderDialog(IDialog dialog)
    {
        Console.WriteLine($"[Cupertino] Rendering Dialog: {dialog.Title}");
        foreach (var child in dialog.Children)
        {
            child.Render(new RenderingContext());
        }
    }
}
