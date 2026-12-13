# A reusable local control theme

**Goal:** use a quieter action style in one settings area without changing every button in the
application, replacing its template, or creating a new button subclass.

## Base a local theme on the Kit theme

Put this resource in your view's `Resources`, after the application has registered `KitTheme`:

```xml
<ControlTheme x:Key="QuietAction"
              TargetType="kit:Button"
              BasedOn="{StaticResource {x:Type kit:Button}}">
  <Setter Property="Variant" Value="Outlined" />
  <Setter Property="Size" Value="Small" />
  <Setter Property="CornerRadius" Value="12" />
  <Setter Property="Padding" Value="16,8" />
  <Setter Property="IsRippleEnabled" Value="False" />
</ControlTheme>
```

Apply it only where needed:

```xml
<StackPanel Orientation="Horizontal" Spacing="8">
  <kit:Button Content="Reset preferences" Theme="{StaticResource QuietAction}" />
  <kit:Button Content="Save changes" />
</StackPanel>
```

The first button inherits the Kit's visual structure and interaction styles, with these shared
defaults. The second remains unchanged. A local property value can still override a theme setter:

```xml
<kit:Button Content="Review" Theme="{StaticResource QuietAction}" Size="Large" />
```

## Know which scope you are changing

- A property changes one instance.
- A named local theme shares defaults among the instances that opt into it.
- A design-token resource changes the shared visual vocabulary within its resource scope.
- Replacing `Template` changes the control's visual structure and carries more responsibilities.

The local theme is intentionally based on the original. It retains loading presentation, focus
indication, disabled states, keyboard activation, and touch adaptation. The explicit small size does
not eliminate the Kit's minimum touch target.

## If you eventually replace the template

Start from the control's actual template contract. Preserve required named parts, content and data
template bindings, accessible names, focus indication, and relevant pseudo-class styles. A plain
border with a caption may look like a button but omit loading indicators, ripple presentation, or
adaptive sizing.

Treat template-part names as control-specific, not a universal Kit interface. The recipe does not
need any internal converters or presenters because it keeps the original template.

## Check more than the default state

Test the themed button while disabled and loading, with keyboard focus, and under touch input. Change
between light and dark themes. Confirm the unthemed button next to it remains unchanged.

Related: [Button](/components/button), [Theming](/guide/theming),
[Extending controls](/guide/extending-controls).
