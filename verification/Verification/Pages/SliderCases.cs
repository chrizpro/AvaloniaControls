// Editable consumer examples for AvaloniaControls.Kit.Controls.Slider.
// Generated once from the installed NuGet API. Regeneration overwrites this file.
#nullable enable
#pragma warning disable CS0618, CS8625, CS8600, CS8601, CS8602, CS8603, CS8604
using Avalonia;
using Avalonia.Controls;
using AvaloniaControls.Verification;
namespace AvaloniaControls.Verification.Pages;
public static class SliderCases
{
    public static object Create()
    {
        var control = new global::AvaloniaControls.Kit.Controls.Slider();
        SampleSetup.Initialize(control);
        return control;
    }
    public static IEnumerable<VerificationCase> Cases()
    {
        yield return new("Default", "Default", "Scenario", "Interact with the seeded default control. Verify appearance, keyboard focus, and pointer/touch behavior.", "SampleSetup.Initialize(control);", _ => { }, o => o);

        // Slider.AllowThumbSwap
        yield return new(
            "AllowThumbSwap/0", "AllowThumbSwap", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AllowThumbSwap = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).AllowThumbSwap = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).AllowThumbSwap);

        // Slider.AllowThumbSwap
        yield return new(
            "AllowThumbSwap/1", "AllowThumbSwap", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.AllowThumbSwap = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).AllowThumbSwap = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).AllowThumbSwap);

        // Slider.CanChangeRange
        yield return new(
            "CanChangeRange/0", "CanChangeRange", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanChangeRange = (arg0) =\u003E false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).CanChangeRange = (arg0) => false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).CanChangeRange);

        // Slider.CanChangeRange
        yield return new(
            "CanChangeRange/1", "CanChangeRange", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanChangeRange = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).CanChangeRange = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).CanChangeRange);

        // Slider.CanChangeValue
        yield return new(
            "CanChangeValue/0", "CanChangeValue", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanChangeValue = (arg0) =\u003E false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).CanChangeValue = (arg0) => false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).CanChangeValue);

        // Slider.CanChangeValue
        yield return new(
            "CanChangeValue/1", "CanChangeValue", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CanChangeValue = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).CanChangeValue = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).CanChangeValue);

        // Slider.DisplayValue
        yield return new(
            "DisplayValue/0", "DisplayValue", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DisplayValue;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).DisplayValue);

        // Slider.ErrorText
        yield return new(
            "ErrorText/0", "ErrorText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ErrorText = \u0022Sample text for ErrorText\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ErrorText = "Sample text for ErrorText"; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ErrorText);

        // Slider.ErrorText
        yield return new(
            "ErrorText/1", "ErrorText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ErrorText = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ErrorText = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ErrorText);

        // Slider.ErrorText
        yield return new(
            "ErrorText/2", "ErrorText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ErrorText = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ErrorText = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ErrorText);

        // Slider.HelperText
        yield return new(
            "HelperText/0", "HelperText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HelperText = \u0022Sample text for HelperText\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).HelperText = "Sample text for HelperText"; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).HelperText);

        // Slider.HelperText
        yield return new(
            "HelperText/1", "HelperText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HelperText = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).HelperText = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).HelperText);

        // Slider.HelperText
        yield return new(
            "HelperText/2", "HelperText", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HelperText = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).HelperText = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).HelperText);

        // Slider.IsRange
        yield return new(
            "IsRange/0", "IsRange", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsRange = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).IsRange = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsRange);

        // Slider.IsRange
        yield return new(
            "IsRange/1", "IsRange", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsRange = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).IsRange = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsRange);

        // Slider.IsReadOnly
        yield return new(
            "IsReadOnly/0", "IsReadOnly", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsReadOnly = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).IsReadOnly = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsReadOnly);

        // Slider.IsReadOnly
        yield return new(
            "IsReadOnly/1", "IsReadOnly", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsReadOnly = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).IsReadOnly = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsReadOnly);

        // Slider.Label
        yield return new(
            "Label/0", "Label", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Label = \u0022Label sample\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Label = "Label sample"; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Label);

        // Slider.Label
        yield return new(
            "Label/1", "Label", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Label = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Label = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Label);

        // Slider.Label
        yield return new(
            "Label/2", "Label", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Label = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Label = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Label);

        // Slider.Mapping
        yield return new(
            "Mapping/0", "Mapping", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Minimum = 1; control.Mapping = new global::AvaloniaControls.Kit.Controls.LogarithmicSliderScale();",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Minimum = 1; ((global::AvaloniaControls.Kit.Controls.Slider)o).Mapping = new global::AvaloniaControls.Kit.Controls.LogarithmicSliderScale(); },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Mapping);

        // Slider.Mapping
        yield return new(
            "Mapping/1", "Mapping", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Mapping = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Mapping = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Mapping);

        // Slider.Marks
        yield return new(
            "Marks/0", "Marks", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Marks;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Marks);

        // Slider.MinimumDistance
        yield return new(
            "MinimumDistance/0", "MinimumDistance", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinimumDistance = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).MinimumDistance = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).MinimumDistance);

        // Slider.Origin
        yield return new(
            "Origin/0", "Origin", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Origin = global::AvaloniaControls.Kit.Controls.SliderOrigin.Start;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Origin = global::AvaloniaControls.Kit.Controls.SliderOrigin.Start; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Origin);

        // Slider.Origin
        yield return new(
            "Origin/1", "Origin", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Origin = global::AvaloniaControls.Kit.Controls.SliderOrigin.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Origin = global::AvaloniaControls.Kit.Controls.SliderOrigin.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Origin);

        // Slider.Origin
        yield return new(
            "Origin/2", "Origin", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Origin = global::AvaloniaControls.Kit.Controls.SliderOrigin.End;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Origin = global::AvaloniaControls.Kit.Controls.SliderOrigin.End; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Origin);

        // Slider.Range
        yield return new(
            "Range/0", "Range", "Kit Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Range;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Range);

        // Slider.Scale
        yield return new(
            "Scale/0", "Scale", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Scale = (arg0) =\u003E 4d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Scale = (arg0) => 4d; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Scale);

        // Slider.Scale
        yield return new(
            "Scale/1", "Scale", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Scale = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Scale = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Scale);

        // Slider.ShowTicks
        yield return new(
            "ShowTicks/0", "ShowTicks", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowTicks = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ShowTicks = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ShowTicks);

        // Slider.ShowTicks
        yield return new(
            "ShowTicks/1", "ShowTicks", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowTicks = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ShowTicks = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ShowTicks);

        // Slider.ShowValue
        yield return new(
            "ShowValue/0", "ShowValue", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowValue = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ShowValue = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ShowValue);

        // Slider.ShowValue
        yield return new(
            "ShowValue/1", "ShowValue", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowValue = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ShowValue = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ShowValue);

        // Slider.ShowValueTooltip
        yield return new(
            "ShowValueTooltip/0", "ShowValueTooltip", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowValueTooltip = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ShowValueTooltip = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ShowValueTooltip);

        // Slider.ShowValueTooltip
        yield return new(
            "ShowValueTooltip/1", "ShowValueTooltip", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ShowValueTooltip = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ShowValueTooltip = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ShowValueTooltip);

        // Slider.Size
        yield return new(
            "Size/0", "Size", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Size = global::AvaloniaControls.Kit.Controls.ControlSize.Small;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Size = global::AvaloniaControls.Kit.Controls.ControlSize.Small; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Size);

        // Slider.Size
        yield return new(
            "Size/1", "Size", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Size = global::AvaloniaControls.Kit.Controls.ControlSize.Medium;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Size = global::AvaloniaControls.Kit.Controls.ControlSize.Medium; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Size);

        // Slider.Size
        yield return new(
            "Size/2", "Size", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Size = global::AvaloniaControls.Kit.Controls.ControlSize.Large;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Size = global::AvaloniaControls.Kit.Controls.ControlSize.Large; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Size);

        // Slider.SnapToMarksOnly
        yield return new(
            "SnapToMarksOnly/0", "SnapToMarksOnly", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SnapToMarksOnly = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).SnapToMarksOnly = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).SnapToMarksOnly);

        // Slider.SnapToMarksOnly
        yield return new(
            "SnapToMarksOnly/1", "SnapToMarksOnly", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SnapToMarksOnly = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).SnapToMarksOnly = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).SnapToMarksOnly);

        // Slider.TrackMode
        yield return new(
            "TrackMode/0", "TrackMode", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TrackMode = global::AvaloniaControls.Kit.Controls.SliderTrackMode.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).TrackMode = global::AvaloniaControls.Kit.Controls.SliderTrackMode.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).TrackMode);

        // Slider.TrackMode
        yield return new(
            "TrackMode/1", "TrackMode", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TrackMode = global::AvaloniaControls.Kit.Controls.SliderTrackMode.Inverted;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).TrackMode = global::AvaloniaControls.Kit.Controls.SliderTrackMode.Inverted; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).TrackMode);

        // Slider.TrackMode
        yield return new(
            "TrackMode/2", "TrackMode", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TrackMode = global::AvaloniaControls.Kit.Controls.SliderTrackMode.None;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).TrackMode = global::AvaloniaControls.Kit.Controls.SliderTrackMode.None; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).TrackMode);

        // Slider.UpperValue
        yield return new(
            "UpperValue/0", "UpperValue", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UpperValue = 4d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).UpperValue = 4d; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).UpperValue);

        // Slider.ValueFormat
        yield return new(
            "ValueFormat/0", "ValueFormat", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ValueFormat = \u00220.00\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueFormat = "0.00"; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueFormat);

        // Slider.ValueFormat
        yield return new(
            "ValueFormat/1", "ValueFormat", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ValueFormat = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueFormat = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueFormat);

        // Slider.ValueFormat
        yield return new(
            "ValueFormat/2", "ValueFormat", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ValueFormat = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueFormat = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueFormat);

        // Slider.ValueLabelMode
        yield return new(
            "ValueLabelMode/0", "ValueLabelMode", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ValueLabelMode = global::AvaloniaControls.Kit.Controls.SliderValueLabelMode.Drag;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueLabelMode = global::AvaloniaControls.Kit.Controls.SliderValueLabelMode.Drag; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueLabelMode);

        // Slider.ValueLabelMode
        yield return new(
            "ValueLabelMode/1", "ValueLabelMode", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ValueLabelMode = global::AvaloniaControls.Kit.Controls.SliderValueLabelMode.HoverOrFocus;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueLabelMode = global::AvaloniaControls.Kit.Controls.SliderValueLabelMode.HoverOrFocus; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueLabelMode);

        // Slider.ValueLabelMode
        yield return new(
            "ValueLabelMode/2", "ValueLabelMode", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ValueLabelMode = global::AvaloniaControls.Kit.Controls.SliderValueLabelMode.Always;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueLabelMode = global::AvaloniaControls.Kit.Controls.SliderValueLabelMode.Always; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueLabelMode);

        // Slider.ValueLabelMode
        yield return new(
            "ValueLabelMode/3", "ValueLabelMode", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ValueLabelMode = global::AvaloniaControls.Kit.Controls.SliderValueLabelMode.Never;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueLabelMode = global::AvaloniaControls.Kit.Controls.SliderValueLabelMode.Never; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueLabelMode);

        // Slider.ValueSuffix
        yield return new(
            "ValueSuffix/0", "ValueSuffix", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ValueSuffix = \u0022ValueSuffix sample\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueSuffix = "ValueSuffix sample"; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueSuffix);

        // Slider.ValueSuffix
        yield return new(
            "ValueSuffix/1", "ValueSuffix", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ValueSuffix = \u0022\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueSuffix = ""; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueSuffix);

        // Slider.ValueSuffix
        yield return new(
            "ValueSuffix/2", "ValueSuffix", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ValueSuffix = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueSuffix = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueSuffix);

        // Slider.ValueTextFormatter
        yield return new(
            "ValueTextFormatter/0", "ValueTextFormatter", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ValueTextFormatter = (arg0) =\u003E \u0022Sample callback result\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueTextFormatter = (arg0) => "Sample callback result"; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueTextFormatter);

        // Slider.ValueTextFormatter
        yield return new(
            "ValueTextFormatter/1", "ValueTextFormatter", "Kit Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ValueTextFormatter = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueTextFormatter = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ValueTextFormatter);

        // StyledElement.ActualThemeVariant
        yield return new(
            "ActualThemeVariant/0", "ActualThemeVariant", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.ActualThemeVariant;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ActualThemeVariant);

        // TemplatedControl.Background
        yield return new(
            "Background/0", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Background = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Background);

        // TemplatedControl.Background
        yield return new(
            "Background/1", "Background", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Background = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Background = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Background);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/0", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.InnerBorderEdge; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/1", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.OuterBorderEdge; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).BackgroundSizing);

        // TemplatedControl.BackgroundSizing
        yield return new(
            "BackgroundSizing/2", "BackgroundSizing", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).BackgroundSizing = global::Avalonia.Media.BackgroundSizing.CenterBorder; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).BackgroundSizing);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/0", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).BorderBrush = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).BorderBrush);

        // TemplatedControl.BorderBrush
        yield return new(
            "BorderBrush/1", "BorderBrush", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderBrush = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).BorderBrush = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).BorderBrush);

        // TemplatedControl.BorderThickness
        yield return new(
            "BorderThickness/0", "BorderThickness", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.BorderThickness = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).BorderThickness = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).BorderThickness);

        // Visual.Bounds
        yield return new(
            "Bounds/0", "Bounds", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Bounds;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Bounds);

        // StyledElement.Classes
        yield return new(
            "Classes/0", "Classes", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Classes;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Classes);

        // Visual.Clip
        yield return new(
            "Clip/0", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = Avalonia.Media.Geometry.Parse(\u0022M 0,0 L 24,0 L 12,24 Z\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Clip = Avalonia.Media.Geometry.Parse("M 0,0 L 24,0 L 12,24 Z"); },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Clip);

        // Visual.Clip
        yield return new(
            "Clip/1", "Clip", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Clip = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Clip = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Clip);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/0", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ClipToBounds = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ClipToBounds);

        // Visual.ClipToBounds
        yield return new(
            "ClipToBounds/1", "ClipToBounds", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ClipToBounds = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ClipToBounds = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ClipToBounds);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/0", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = \u0022Flyout content\u0022 } };",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ContextFlyout = new Avalonia.Controls.Flyout { Content = new Avalonia.Controls.TextBlock { Text = "Flyout content" } }; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ContextFlyout);

        // Control.ContextFlyout
        yield return new(
            "ContextFlyout/1", "ContextFlyout", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextFlyout = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ContextFlyout = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ContextFlyout);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/0", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = \u0022Context action\u0022 } } };",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ContextMenu = new Avalonia.Controls.ContextMenu { Items = { new Avalonia.Controls.MenuItem { Header = "Context action" } } }; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ContextMenu);

        // Control.ContextMenu
        yield return new(
            "ContextMenu/1", "ContextMenu", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ContextMenu = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ContextMenu = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ContextMenu);

        // TemplatedControl.CornerRadius
        yield return new(
            "CornerRadius/0", "CornerRadius", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.CornerRadius = new Avalonia.CornerRadius(16);",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).CornerRadius = new Avalonia.CornerRadius(16); },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).CornerRadius);

        // InputElement.Cursor
        yield return new(
            "Cursor/0", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand);",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand); },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Cursor);

        // InputElement.Cursor
        yield return new(
            "Cursor/1", "Cursor", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Cursor = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Cursor = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Cursor);

        // StyledElement.DataContext
        yield return new(
            "DataContext/0", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = new SampleRow(\u0022Beta\u0022, 42, \u0022Group B\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).DataContext = new SampleRow("Beta", 42, "Group B"); },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).DataContext);

        // StyledElement.DataContext
        yield return new(
            "DataContext/1", "DataContext", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.DataContext = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).DataContext = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).DataContext);

        // Control.DataTemplates
        yield return new(
            "DataTemplates/0", "DataTemplates", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DataTemplates;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).DataTemplates);

        // Layoutable.DesiredSize
        yield return new(
            "DesiredSize/0", "DesiredSize", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.DesiredSize;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).DesiredSize);

        // Visual.Effect
        yield return new(
            "Effect/0", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = new Avalonia.Media.BlurEffect { Radius = 2 };",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Effect = new Avalonia.Media.BlurEffect { Radius = 2 }; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Effect);

        // Visual.Effect
        yield return new(
            "Effect/1", "Effect", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Effect = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Effect = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Effect);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/0", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FlowDirection = global::Avalonia.Media.FlowDirection.LeftToRight; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FlowDirection);

        // Visual.FlowDirection
        yield return new(
            "FlowDirection/1", "FlowDirection", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FlowDirection = global::Avalonia.Media.FlowDirection.RightToLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FlowDirection);

        // InputElement.Focusable
        yield return new(
            "Focusable/0", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Focusable = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Focusable);

        // InputElement.Focusable
        yield return new(
            "Focusable/1", "Focusable", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Focusable = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Focusable = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Focusable);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/0", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate\u003CAvalonia.Controls.Control\u003E(() =\u003E new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) });",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FocusAdorner = new Avalonia.Controls.Templates.FuncTemplate<Avalonia.Controls.Control>(() => new Avalonia.Controls.Border { BorderBrush = Avalonia.Media.Brushes.Coral, BorderThickness = new Thickness(2) }); },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FocusAdorner);

        // Control.FocusAdorner
        yield return new(
            "FocusAdorner/1", "FocusAdorner", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FocusAdorner = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FocusAdorner = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FocusAdorner);

        // TemplatedControl.FontFamily
        yield return new(
            "FontFamily/0", "FontFamily", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFamily = new Avalonia.Media.FontFamily(\u0022monospace\u0022);",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontFamily = new Avalonia.Media.FontFamily("monospace"); },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontFamily);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/0", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse(\u0022tnum\u0022) };",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontFeatures = new Avalonia.Media.FontFeatureCollection { Avalonia.Media.FontFeature.Parse("tnum") }; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontFeatures);

        // TemplatedControl.FontFeatures
        yield return new(
            "FontFeatures/1", "FontFeatures", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontFeatures = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontFeatures = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontFeatures);

        // TemplatedControl.FontSize
        yield return new(
            "FontSize/0", "FontSize", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontSize = 22d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontSize = 22d; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontSize);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/0", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch = global::Avalonia.Media.FontStretch.UltraCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/1", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/2", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Condensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch = global::Avalonia.Media.FontStretch.Condensed; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/3", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch = global::Avalonia.Media.FontStretch.SemiCondensed; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/4", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch = global::Avalonia.Media.FontStretch.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/5", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch = global::Avalonia.Media.FontStretch.SemiExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/6", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.Expanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch = global::Avalonia.Media.FontStretch.Expanded; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/7", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch = global::Avalonia.Media.FontStretch.ExtraExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch);

        // TemplatedControl.FontStretch
        yield return new(
            "FontStretch/8", "FontStretch", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch = global::Avalonia.Media.FontStretch.UltraExpanded; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStretch);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/0", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStyle = global::Avalonia.Media.FontStyle.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/1", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Italic;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStyle = global::Avalonia.Media.FontStyle.Italic; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStyle);

        // TemplatedControl.FontStyle
        yield return new(
            "FontStyle/2", "FontStyle", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontStyle = global::Avalonia.Media.FontStyle.Oblique;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStyle = global::Avalonia.Media.FontStyle.Oblique; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontStyle);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/0", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Thin;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.Thin; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/1", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraLight; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/2", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.UltraLight; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/3", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Light;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.Light; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/4", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiLight;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.SemiLight; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/5", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Normal;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.Normal; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/6", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Regular;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.Regular; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/7", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Medium;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.Medium; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/8", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.DemiBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.DemiBold; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/9", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.SemiBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.SemiBold; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/10", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Bold;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.Bold; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/11", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBold; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/12", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBold;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBold; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/13", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Black;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.Black; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/14", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Heavy;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.Heavy; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/15", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.Solid;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.Solid; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/16", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.ExtraBlack; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.FontWeight
        yield return new(
            "FontWeight/17", "FontWeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.FontWeight = global::Avalonia.Media.FontWeight.UltraBlack;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight = global::Avalonia.Media.FontWeight.UltraBlack; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).FontWeight);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/0", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Foreground = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Foreground);

        // TemplatedControl.Foreground
        yield return new(
            "Foreground/1", "Foreground", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Foreground = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Foreground = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Foreground);

        // InputElement.GestureRecognizers
        yield return new(
            "GestureRecognizers/0", "GestureRecognizers", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.GestureRecognizers;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).GestureRecognizers);

        // Visual.HasMirrorTransform
        yield return new(
            "HasMirrorTransform/0", "HasMirrorTransform", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.HasMirrorTransform;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).HasMirrorTransform);

        // Layoutable.Height
        yield return new(
            "Height/0", "Height", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Height = 160d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Height = 160d; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Height);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/0", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/1", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Left; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/2", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).HorizontalAlignment);

        // Layoutable.HorizontalAlignment
        yield return new(
            "HorizontalAlignment/3", "HorizontalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).HorizontalAlignment = global::Avalonia.Layout.HorizontalAlignment.Right; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).HorizontalAlignment);

        // Layoutable.IsArrangeValid
        yield return new(
            "IsArrangeValid/0", "IsArrangeValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsArrangeValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsArrangeValid);

        // Slider.IsDirectionReversed
        yield return new(
            "IsDirectionReversed/0", "IsDirectionReversed", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsDirectionReversed = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).IsDirectionReversed = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsDirectionReversed);

        // Slider.IsDirectionReversed
        yield return new(
            "IsDirectionReversed/1", "IsDirectionReversed", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsDirectionReversed = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).IsDirectionReversed = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsDirectionReversed);

        // InputElement.IsEffectivelyEnabled
        yield return new(
            "IsEffectivelyEnabled/0", "IsEffectivelyEnabled", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyEnabled;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsEffectivelyEnabled);

        // Visual.IsEffectivelyVisible
        yield return new(
            "IsEffectivelyVisible/0", "IsEffectivelyVisible", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsEffectivelyVisible;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsEffectivelyVisible);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/0", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).IsEnabled = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsEnabled);

        // InputElement.IsEnabled
        yield return new(
            "IsEnabled/1", "IsEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsEnabled = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).IsEnabled = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsEnabled);

        // InputElement.IsFocused
        yield return new(
            "IsFocused/0", "IsFocused", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsFocused;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsFocused);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/0", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).IsHitTestVisible = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsHitTestVisible);

        // InputElement.IsHitTestVisible
        yield return new(
            "IsHitTestVisible/1", "IsHitTestVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsHitTestVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).IsHitTestVisible = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsHitTestVisible);

        // StyledElement.IsInitialized
        yield return new(
            "IsInitialized/0", "IsInitialized", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsInitialized;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsInitialized);

        // InputElement.IsKeyboardFocusWithin
        yield return new(
            "IsKeyboardFocusWithin/0", "IsKeyboardFocusWithin", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsKeyboardFocusWithin;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsKeyboardFocusWithin);

        // Control.IsLoaded
        yield return new(
            "IsLoaded/0", "IsLoaded", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsLoaded;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsLoaded);

        // Layoutable.IsMeasureValid
        yield return new(
            "IsMeasureValid/0", "IsMeasureValid", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsMeasureValid;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsMeasureValid);

        // InputElement.IsPointerOver
        yield return new(
            "IsPointerOver/0", "IsPointerOver", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.IsPointerOver;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsPointerOver);

        // Slider.IsSnapToTickEnabled
        yield return new(
            "IsSnapToTickEnabled/0", "IsSnapToTickEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsSnapToTickEnabled = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).IsSnapToTickEnabled = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsSnapToTickEnabled);

        // Slider.IsSnapToTickEnabled
        yield return new(
            "IsSnapToTickEnabled/1", "IsSnapToTickEnabled", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsSnapToTickEnabled = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).IsSnapToTickEnabled = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsSnapToTickEnabled);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/0", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).IsTabStop = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsTabStop);

        // InputElement.IsTabStop
        yield return new(
            "IsTabStop/1", "IsTabStop", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsTabStop = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).IsTabStop = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsTabStop);

        // Visual.IsVisible
        yield return new(
            "IsVisible/0", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).IsVisible = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsVisible);

        // Visual.IsVisible
        yield return new(
            "IsVisible/1", "IsVisible", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.IsVisible = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).IsVisible = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).IsVisible);

        // InputElement.KeyBindings
        yield return new(
            "KeyBindings/0", "KeyBindings", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.KeyBindings;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).KeyBindings);

        // RangeBase.LargeChange
        yield return new(
            "LargeChange/0", "LargeChange", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.LargeChange = 4d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).LargeChange = 4d; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).LargeChange);

        // Layoutable.Margin
        yield return new(
            "Margin/0", "Margin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Margin = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Margin = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Margin);

        // Layoutable.MaxHeight
        yield return new(
            "MaxHeight/0", "MaxHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxHeight = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).MaxHeight = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).MaxHeight);

        // RangeBase.Maximum
        yield return new(
            "Maximum/0", "Maximum", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Maximum = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Maximum = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Maximum);

        // Layoutable.MaxWidth
        yield return new(
            "MaxWidth/0", "MaxWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MaxWidth = 800d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).MaxWidth = 800d; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).MaxWidth);

        // Layoutable.MinHeight
        yield return new(
            "MinHeight/0", "MinHeight", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinHeight = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).MinHeight = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).MinHeight);

        // RangeBase.Minimum
        yield return new(
            "Minimum/0", "Minimum", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Minimum = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Minimum = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Minimum);

        // Layoutable.MinWidth
        yield return new(
            "MinWidth/0", "MinWidth", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.MinWidth = 0d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).MinWidth = 0d; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).MinWidth);

        // StyledElement.Name
        yield return new(
            "Name/0", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new Slider { Name = \u0022Name sample\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.Slider { Name = "Name sample" }));

        // StyledElement.Name
        yield return new(
            "Name/1", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new Slider { Name = \u0022\u0022 };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.Slider { Name = "" }));

        // StyledElement.Name
        yield return new(
            "Name/2", "Name", "Inherited Initialization",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "new Slider { Name = null };",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Name, () => SampleSetup.Prepared(new global::AvaloniaControls.Kit.Controls.Slider { Name = null }));

        // Visual.Opacity
        yield return new(
            "Opacity/0", "Opacity", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Opacity = 0.45d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Opacity = 0.45d; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Opacity);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/0", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = Avalonia.Media.Brushes.Coral;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).OpacityMask = Avalonia.Media.Brushes.Coral; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).OpacityMask);

        // Visual.OpacityMask
        yield return new(
            "OpacityMask/1", "OpacityMask", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.OpacityMask = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).OpacityMask = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).OpacityMask);

        // Slider.Orientation
        yield return new(
            "Orientation/0", "Orientation", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Orientation = global::Avalonia.Layout.Orientation.Horizontal;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Orientation = global::Avalonia.Layout.Orientation.Horizontal; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Orientation);

        // Slider.Orientation
        yield return new(
            "Orientation/1", "Orientation", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Orientation = global::Avalonia.Layout.Orientation.Vertical;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Orientation = global::Avalonia.Layout.Orientation.Vertical; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Orientation);

        // TemplatedControl.Padding
        yield return new(
            "Padding/0", "Padding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Padding = new Thickness(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Padding = new Thickness(12); },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Padding);

        // StyledElement.Parent
        yield return new(
            "Parent/0", "Parent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Parent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Parent);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/0", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = new Avalonia.Media.RotateTransform(12);",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).RenderTransform = new Avalonia.Media.RotateTransform(12); },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).RenderTransform);

        // Visual.RenderTransform
        yield return new(
            "RenderTransform/1", "RenderTransform", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransform = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).RenderTransform = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).RenderTransform);

        // Visual.RenderTransformOrigin
        yield return new(
            "RenderTransformOrigin/0", "RenderTransformOrigin", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative);",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).RenderTransformOrigin = new Avalonia.RelativePoint(0.25, 0.75, Avalonia.RelativeUnit.Relative); },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).RenderTransformOrigin);

        // StyledElement.Resources
        yield return new(
            "Resources/0", "Resources", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Resources = new Avalonia.Controls.ResourceDictionary { [\u0022VerificationAccent\u0022] = Avalonia.Media.Brushes.Coral };",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Resources = new Avalonia.Controls.ResourceDictionary { ["VerificationAccent"] = Avalonia.Media.Brushes.Coral }; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Resources);

        // RangeBase.SmallChange
        yield return new(
            "SmallChange/0", "SmallChange", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.SmallChange = 4d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).SmallChange = 4d; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).SmallChange);

        // StyledElement.StyleKey
        yield return new(
            "StyleKey/0", "StyleKey", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.StyleKey;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).StyleKey);

        // StyledElement.Styles
        yield return new(
            "Styles/0", "Styles", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.Styles;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Styles);

        // InputElement.TabIndex
        yield return new(
            "TabIndex/0", "TabIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TabIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).TabIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).TabIndex);

        // Control.Tag
        yield return new(
            "Tag/0", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = \u0022Beta\u0022;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Tag = "Beta"; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Tag);

        // Control.Tag
        yield return new(
            "Tag/1", "Tag", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Tag = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Tag = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Tag);

        // TemplatedControl.Template
        yield return new(
            "Template/0", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)control);",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Template = SampleData.ControlTemplate((Avalonia.Controls.Primitives.TemplatedControl)o); },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Template);

        // TemplatedControl.Template
        yield return new(
            "Template/1", "Template", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Template = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Template = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Template);

        // StyledElement.TemplatedParent
        yield return new(
            "TemplatedParent/0", "TemplatedParent", "Inherited Observe",
            "Read-only property: interact with the control, then inspect its live value. Collection properties are seeded in SampleSetup where applicable.",
            "var observed = control.TemplatedParent;",
            o => {  },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).TemplatedParent);

        // StyledElement.Theme
        yield return new(
            "Theme/0", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = SampleData.Theme((Avalonia.StyledElement)control);",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Theme = SampleData.Theme((Avalonia.StyledElement)o); },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Theme);

        // StyledElement.Theme
        yield return new(
            "Theme/1", "Theme", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Theme = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Theme = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Theme);

        // Slider.TickFrequency
        yield return new(
            "TickFrequency/0", "TickFrequency", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TickFrequency = 4d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).TickFrequency = 4d; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).TickFrequency);

        // Slider.TickPlacement
        yield return new(
            "TickPlacement/0", "TickPlacement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TickPlacement = global::Avalonia.Controls.TickPlacement.None;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).TickPlacement = global::Avalonia.Controls.TickPlacement.None; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).TickPlacement);

        // Slider.TickPlacement
        yield return new(
            "TickPlacement/1", "TickPlacement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TickPlacement = global::Avalonia.Controls.TickPlacement.TopLeft;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).TickPlacement = global::Avalonia.Controls.TickPlacement.TopLeft; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).TickPlacement);

        // Slider.TickPlacement
        yield return new(
            "TickPlacement/2", "TickPlacement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TickPlacement = global::Avalonia.Controls.TickPlacement.BottomRight;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).TickPlacement = global::Avalonia.Controls.TickPlacement.BottomRight; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).TickPlacement);

        // Slider.TickPlacement
        yield return new(
            "TickPlacement/3", "TickPlacement", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.TickPlacement = global::Avalonia.Controls.TickPlacement.Outside;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).TickPlacement = global::Avalonia.Controls.TickPlacement.Outside; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).TickPlacement);

        // Slider.Ticks
        yield return new(
            "Ticks/0", "Ticks", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Ticks = new global::Avalonia.Collections.AvaloniaList\u003Cglobal::System.Double\u003E { 2d, 8d, 5d, 11d, 7d };",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Ticks = new global::Avalonia.Collections.AvaloniaList<global::System.Double> { 2d, 8d, 5d, 11d, 7d }; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Ticks);

        // Slider.Ticks
        yield return new(
            "Ticks/1", "Ticks", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Ticks = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Ticks = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Ticks);

        // Animatable.Transitions
        yield return new(
            "Transitions/0", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } };",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Transitions = new Avalonia.Animation.Transitions { new Avalonia.Animation.DoubleTransition { Property = Avalonia.Visual.OpacityProperty, Duration = TimeSpan.FromMilliseconds(400) } }; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Transitions);

        // Animatable.Transitions
        yield return new(
            "Transitions/1", "Transitions", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Transitions = null;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Transitions = null; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Transitions);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/0", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = true;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).UseLayoutRounding = true; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).UseLayoutRounding);

        // Layoutable.UseLayoutRounding
        yield return new(
            "UseLayoutRounding/1", "UseLayoutRounding", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.UseLayoutRounding = false;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).UseLayoutRounding = false; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).UseLayoutRounding);

        // RangeBase.Value
        yield return new(
            "Value/0", "Value", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Value = 4d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Value = 4d; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Value);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/0", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Stretch; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/1", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Top; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/2", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).VerticalAlignment);

        // Layoutable.VerticalAlignment
        yield return new(
            "VerticalAlignment/3", "VerticalAlignment", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Bottom; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).VerticalAlignment);

        // Layoutable.Width
        yield return new(
            "Width/0", "Width", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.Width = 280d;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).Width = 280d; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).Width);

        // Visual.ZIndex
        yield return new(
            "ZIndex/0", "ZIndex", "Inherited Assignment",
            "Compare with Default, inspect the live value, and interact with the control. Each example changes one property on a fresh seeded instance; edit the code to combine properties.",
            "control.ZIndex = 0;",
            o => { ((global::AvaloniaControls.Kit.Controls.Slider)o).ZIndex = 0; },
            o => ((global::AvaloniaControls.Kit.Controls.Slider)o).ZIndex);
    }
    public static void WireEvents(object instance, Action<string> log)
    {
        var control = (global::AvaloniaControls.Kit.Controls.Slider)instance;
        control.ValueCommitted += (arg0, arg1) => log("ValueCommitted");
        control.PreviewChanged += (arg0, arg1) => log("PreviewChanged");
        control.InteractionCanceled += (arg0, arg1) => log("InteractionCanceled");
        control.RangePreviewChanged += (arg0, arg1) => log("RangePreviewChanged");
        control.RangeCommitted += (arg0, arg1) => log("RangeCommitted");
        control.RangeInteractionCanceled += (arg0, arg1) => log("RangeInteractionCanceled");
        control.ValueChanged += (arg0, arg1) => log("ValueChanged");
        control.GotFocus += (arg0, arg1) => log("GotFocus");
        control.LostFocus += (arg0, arg1) => log("LostFocus");
    }
}
