using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrossPlatformUISimulator.Core.Common;

public enum WidgetType { Button, TextBox, Panel, Slider, LegacyRenderer }
public enum ThemeType { Fluent, Cupertino, Material }
public enum UIEventType { Click, Move, StateChange, LayoutChanged }
public enum LifecycleStep { Initialize, LoadResources, ApplyTheme, Validate, PreRender, Render, PostRender, Cleanup }
