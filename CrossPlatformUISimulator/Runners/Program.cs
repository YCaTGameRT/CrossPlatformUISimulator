using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using CrossPlatformUISimulator.Creational.FactoryMethod;
using CrossPlatformUISimulator.Infrastructure.Singleton;
using CrossPlatformUISimulator.Structural.Facade;
using CrossPlatformUISimulator.Structural.Flyweight;

namespace CrossPlatformUISimulator;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("=== CrossPlatformUISimulator ===\n");

        var telemetry = ApplicationTelemetrySingleton.Instance;
        var widgetFactory = new StandardWidgetFactory();
        var facade = new UISystemFacade(widgetFactory);

        var dialog = facade.CreateDialog("Test Dialog", ThemeType.Fluent);
        var flyweightFactory = new FlyweightFactory();

        var styleKey = new StyleKey("Segoe UI", 12, false, Color.Blue, Color.Gray);
        var style = flyweightFactory.GetFlyweight(styleKey);

        Console.WriteLine($"\nStyle created: {style.Font.DisplayName}");
        Console.WriteLine($"Flyweight stats: Hits={flyweightFactory.GetMetrics().Hits}, Misses={flyweightFactory.GetMetrics().Misses}");

        var ctx = new RenderingContext();
        facade.RenderAllToContext(ctx);
        facade.LogCurrentMetrics();

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
