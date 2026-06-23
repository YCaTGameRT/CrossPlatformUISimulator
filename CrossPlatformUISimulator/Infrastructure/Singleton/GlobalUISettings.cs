using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Common;

namespace CrossPlatformUISimulator.Infrastructure.Telemetry;

public readonly record struct GlobalUISettings(
    ThemeType CurrentTheme,
    int TotalOperations,
    long MemoryUsage
);
