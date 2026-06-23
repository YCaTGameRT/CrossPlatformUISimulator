using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Infrastructure.Telemetry;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Infrastructure.Singleton;

public sealed class ApplicationTelemetrySingleton : IApplicationTelemetry
{
    private static readonly Lazy<ApplicationTelemetrySingleton> _instance = new(
        () => new ApplicationTelemetrySingleton(),
        LazyThreadSafetyMode.ExecutionAndPublication
    );

    private readonly ConcurrentDictionary<string, int> _operationCounts = new();
    private GlobalUISettings _currentSettings;

    private ApplicationTelemetrySingleton()
    {
        _currentSettings = new GlobalUISettings(ThemeType.Fluent, 0, 0);
        _operationCounts["Startup"] = 1;
    }

    public static ApplicationTelemetrySingleton Instance => _instance.Value;

    public void LogOperation(string category, string action, TimeSpan duration, string? metadata = null)
    {
        var key = $"{category}.{action}";
        _operationCounts.AddOrUpdate(key, 1, (_, count) => count + 1);

        _currentSettings = new GlobalUISettings(
            _currentSettings.CurrentTheme,
            _currentSettings.TotalOperations + 1,
            _currentSettings.MemoryUsage
        );
    }

    public IReadOnlyDictionary<string, int> GetOperationCounts()
    {
        return new ReadOnlyDictionary<string, int>(_operationCounts);
    }

    public GlobalUISettings GetCurrentSettings()
    {
        return _currentSettings;
    }

    public void ResetForTesting()
    {
        _operationCounts.Clear();
        _currentSettings = new GlobalUISettings(ThemeType.Fluent, 0, 0);
    }
}
