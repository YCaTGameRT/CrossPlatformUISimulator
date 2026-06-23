using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using CrossPlatformUISimulator.Creational.Builder;
using CrossPlatformUISimulator.Creational.FactoryMethod;
using CrossPlatformUISimulator.Infrastructure.Singleton;
using CrossPlatformUISimulator.Structural.Bridge;
using CrossPlatformUISimulator.Structural.Composite;
using CrossPlatformUISimulator.Structural.Decorator;

namespace CrossPlatformUISimulator.Structural.Facade;

public class UISystemFacade : IUISystemFacade
{
    private IContainerComponent? _rootTree;
    private IThemeFactory? _currentThemeFactory;
    private readonly IWidgetFactory _widgetFactory;
    private readonly object _lock = new();

    public UISystemFacade(IWidgetFactory widgetFactory)
    {
        _widgetFactory = widgetFactory;
    }

    public IContainerComponent CreateDialog(string title, ThemeType theme)
    {
        lock (_lock)
        {
            var themeFactory = GetThemeFactory(theme);
            _currentThemeFactory = themeFactory;

            var builder = new DialogBuilder(Guid.NewGuid().ToString());
            var director = new ErrorDialogDirector();
            var dialog = director.CreateErrorDialog(builder, themeFactory);

            var decorated = dialog as IContainerComponent;

            if (decorated != null)
            {
                var components = decorated.Children.ToList();
                foreach (var component in components)
                {
                    decorated.RemoveChild(component);

                    var withBorder = new BorderDecorator(component, Color.Blue);
                    var withLog = new RenderLogDecorator(withBorder);

                    decorated.AddChild(withLog);
                }
            }

            _rootTree = decorated;
            ApplicationTelemetrySingleton.Instance.LogOperation("Facade", "CreateDialog", TimeSpan.Zero);

            return decorated!;
        }
    }

    public void ApplyGlobalTheme(ThemeType theme)
    {
        lock (_lock)
        {
            if (_rootTree == null)
            {
                throw new InvalidOperationException("No root tree to apply theme to");
            }

            var newTheme = GetThemeFactory(theme);
            _currentThemeFactory = newTheme;
            var newStrategy = newTheme.CreateRenderingStrategy();

            ApplyStrategyToTree(_rootTree, newStrategy);

            ApplicationTelemetrySingleton.Instance.LogOperation("Facade", "ApplyGlobalTheme", TimeSpan.Zero);
        }
    }

    public void RenderAllToContext(IRenderingContext ctx)
    {
        lock (_lock)
        {
            if (_rootTree == null)
            {
                Console.WriteLine("[Facade] No tree to render");
                return;
            }

            Console.WriteLine("[Facade] Starting render of entire tree");
            var start = DateTime.UtcNow;

            _rootTree.Render(ctx);

            var duration = DateTime.UtcNow - start;
            Console.WriteLine($"[Facade] Render completed in {duration.TotalMilliseconds:F2}ms");
            ApplicationTelemetrySingleton.Instance.LogOperation("Facade", "RenderAllToContext", duration);
        }
    }

    public void LogCurrentMetrics()
    {
        var telemetry = ApplicationTelemetrySingleton.Instance;
        var counts = telemetry.GetOperationCounts();

        Console.WriteLine("\n=== Current Metrics ===");
        foreach (var kvp in counts)
        {
            Console.WriteLine($"  {kvp.Key}: {kvp.Value} operations");
        }

        var settings = telemetry.GetCurrentSettings();
        Console.WriteLine($"  Current theme: {settings.CurrentTheme}");
        Console.WriteLine($"  Total operations: {settings.TotalOperations}");
        Console.WriteLine("========================");
    }

    public IUIComponent? FindComponent(string id)
    {
        lock (_lock)
        {
            return _rootTree?.FindById<IUIComponent>(id);
        }
    }

    private IThemeFactory GetThemeFactory(ThemeType theme)
    {
        return theme switch
        {
            ThemeType.Fluent => new FluentThemeFactory(),
            ThemeType.Cupertino => new CupertinoThemeFactory(),
            _ => new FluentThemeFactory()
        };
    }

    private void ApplyStrategyToTree(IUIComponent component, IRenderingStrategy strategy)
    {
        if (component is UIComponentBase bridgeComponent)
        {
            bridgeComponent.SwitchRenderingStrategy(strategy);
        }

        if (component is IContainerComponent container)
        {
            foreach (var child in container.Children)
            {
                ApplyStrategyToTree(child, strategy);
            }
        }
    }
}
