using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Core.Abstractions;

public interface IDialogRenderer
{
    void RenderDialog(IDialog dialog);
}
