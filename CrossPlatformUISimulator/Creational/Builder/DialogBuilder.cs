using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CrossPlatformUISimulator.Core.Abstractions;
using CrossPlatformUISimulator.Core.Common;
using CrossPlatformUISimulator.Core.Exceptions;
using CrossPlatformUISimulator.Creational.AbstractFactory;
using CrossPlatformUISimulator.Creational.FactoryMethod;
using CrossPlatformUISimulator.Structural.Composite;

namespace CrossPlatformUISimulator.Creational.Builder;

public class DialogBuilder : IContainerBuilder
{
    private string? _title;
    private string? _iconPath;
    private IThemeFactory? _themeFactory;
    private readonly List<IWidget> _widgets = new();
    private readonly string _dialogId;
    private bool _isBuilt;

    public DialogBuilder(string dialogId = "Dialog")
    {
        _dialogId = dialogId;
    }

    public IContainerBuilder SetTitle(string title)
    {
        _title = title;
        return this;
    }

    public IContainerBuilder AddButton(WidgetConfig config)
    {
        if (_themeFactory == null)
        {
            throw new ValidationException("Theme must be configured before adding widgets");
        }
        var button = _themeFactory.CreateButton();
        if (button is IWidget widget)
        {
            _widgets.Add(widget);
        }
        return this;
    }

    public IContainerBuilder SetIcon(string iconPath)
    {
        _iconPath = iconPath;
        return this;
    }

    public IContainerBuilder ConfigureTheme(IThemeFactory theme)
    {
        _themeFactory = theme;
        return this;
    }

    public IContainerBuilder AddCustomWidget(IWidget widget)
    {
        _widgets.Add(widget);
        return this;
    }

    public IDialog Build()
    {
        if (_isBuilt)
        {
            throw new InvalidOperationException("Dialog already built. Create a new builder.");
        }

        if (string.IsNullOrWhiteSpace(_title))
        {
            throw new ValidationException("Dialog title is required");
        }

        if (_themeFactory == null)
        {
            throw new ValidationException("Theme must be configured before building");
        }

        if (_widgets.Count == 0)
        {
            throw new ValidationException("Dialog must contain at least one widget");
        }

        _isBuilt = true;
        var dialog = new DialogComponent(_dialogId, _title, _widgets.ToArray());

        foreach (var widget in _widgets)
        {
            if (dialog is IContainerComponent container)
            {
                container.AddChild(widget);
            }
        }

        return dialog;
    }
}
