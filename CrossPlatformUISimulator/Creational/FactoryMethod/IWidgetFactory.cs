using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;

namespace CrossPlatformUISimulator.Creational.FactoryMethod;

public interface IWidgetFactory
{
    IWidget CreateWidget(WidgetConfig config);
}
