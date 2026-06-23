using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Core.Exceptions;

public class IncompatibleThemeException : Exception
{
    public IncompatibleThemeException(string message) : base(message) { }
    public IncompatibleThemeException(string message, Exception inner) : base(message, inner) { }
}
