using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Core.Abstractions;

public interface IDialog : IUIComponent
{
    string Title { get; }
    IReadOnlyList<IUIComponent> Children { get; }
}
