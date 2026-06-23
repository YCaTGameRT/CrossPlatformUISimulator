using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Core.Common;

public record WidgetConfig
{
    public required string Id { get; init; }
    public required WidgetType Type { get; init; }
    public Point? Position { get; init; }
    public Dictionary<string, object>? Parameters { get; init; }
}
