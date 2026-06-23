using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Concurrent;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Infrastructure.Singleton;

namespace CrossPlatformUISimulator.Structural.Flyweight;

public class StyleKey : IEquatable<StyleKey>
{
    public string FontName { get; }
    public int FontSize { get; }
    public bool Bold { get; }
    public Color Primary { get; }
    public Color Secondary { get; }

    public StyleKey(string fontName, int fontSize, bool bold, Color primary, Color secondary)
    {
        FontName = fontName;
        FontSize = fontSize;
        Bold = bold;
        Primary = primary;
        Secondary = secondary;
    }

    public bool Equals(StyleKey? other)
    {
        if (other == null) return false;
        return FontName == other.FontName &&
               FontSize == other.FontSize &&
               Bold == other.Bold &&
               Primary == other.Primary &&
               Secondary == other.Secondary;
    }

    public override bool Equals(object? obj) => Equals(obj as StyleKey);
    public override int GetHashCode() => HashCode.Combine(FontName, FontSize, Bold, Primary, Secondary);
}

public class FlyweightFactory
{
    private readonly ConcurrentDictionary<StyleKey, IUIStyleFlyweight> _cache = new();
    private long _hits;
    private long _misses;

    public IUIStyleFlyweight GetFlyweight(StyleKey key)
    {
        if (_cache.TryGetValue(key, out var existing))
        {
            Interlocked.Increment(ref _hits);
            return existing;
        }

        Interlocked.Increment(ref _misses);
        var flyweight = CreateFlyweight(key);
        _cache.TryAdd(key, flyweight);

        var telemetry = ApplicationTelemetrySingleton.Instance;
        telemetry.LogOperation("Flyweight", "Create", TimeSpan.Zero);

        return flyweight;
    }

    private IUIStyleFlyweight CreateFlyweight(StyleKey key)
    {
        var font = new FontMetrics(key.FontName, key.FontSize, key.Bold, false);
        var palette = new ColorPalette(key.Primary, key.Secondary, Color.White, Color.Black);

        return new UIStyleFlyweight(Guid.NewGuid(), font, palette);
    }

    public (long Hits, long Misses, int Total) GetMetrics()
    {
        return (_hits, _misses, _cache.Count);
    }
}
