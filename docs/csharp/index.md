# C# API

Use Kit controls without writing XAML. This reference focuses on constructing controls, binding
properties, handling events, and using public supporting types from C#.

The [component guides](/components/) explain appearance and interactive options. [Recipes](/recipes/)
combine controls into application features. This section answers a different question: **what can I
construct, call, bind, or override in code?**

## Start here

- [Code-first setup](/csharp/code-first): register `KitTheme`, construct a view, and connect a binding.
- [Class index](/csharp/classes): every public type grouped by namespace, including the helpers and base classes for building custom controls.

## Control classes

Every public control class has a reference page, listed by namespace in the [Class index](/csharp/classes);
most of `AvaloniaControls.Kit.Controls` is in the [Controls namespace](/csharp/namespaces/controls).

- [Button](/csharp/button): construction, properties, commands, activation, templates, and inheritance.
- [Dialog](/csharp/dialog): create an in-tree dialog, control its lifecycle, and apply dismissal policies.

The other pages follow the same layout: definition, remarks, examples, constructors, fields, properties,
methods, events, and inherited members. Only some carry a hand-written example.

## Public supporting types

- [KitAdaptive](/csharp/kit-adaptive): inherited overrides, resolved values, and width classification.
- [Chart data types](/csharp/chart-data): `ChartPoint`, `BoxPlotItem`, `HeatMapCell`, and `BubbleMapPoint`.
- [Markdown helpers](/csharp/markdown): text edits and lightweight preview rendering.

These supporting APIs are already public. This section does not make internal gesture trackers,
adaptive watchers, or template implementation details part of the supported application API.

## Reading a class page

Each page identifies the namespace and base type, shows a code-first example, and separates Kit
members from inherited Avalonia members. Styled-property identifiers such as `Button.IsLoadingProperty`
are available alongside their ordinary C# properties for binding and property-system operations.

Use a C# alias when Kit and Avalonia types share a name. Keep controls on the UI thread and use a
fresh control instance for each location in the visual tree. Prefer public slots and focused hooks
to depending on the internals of a default template.
