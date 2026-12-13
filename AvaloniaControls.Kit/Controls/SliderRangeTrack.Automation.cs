using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides range slider. automation.</summary>
internal sealed partial class SliderRangeTrack
{
    /// <summary>Provides on create automation peer.</summary>
    protected override AutomationPeer OnCreateAutomationPeer() => new RangePeer(this);
    private sealed class RangePeer(SliderRangeTrack owner) : ControlAutomationPeer(owner)
    {
        /// <summary>Provides get class name core.</summary>
        protected override string GetClassNameCore() => nameof(SliderRangeTrack);
        /// <summary>Provides get automation control type core.</summary>
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Group;
        /// <summary>Provides get children core.</summary>
        protected override IReadOnlyList<AutomationPeer> GetChildrenCore() => [new EndpointPeer(owner, false), new EndpointPeer(owner, true)];
    }
    private sealed class EndpointPeer(SliderRangeTrack owner, bool end) : ControlAutomationPeer(owner), IRangeValueProvider
    {
        /// <summary>Provides get name core.</summary>
        protected override string GetNameCore() => end ? "Range end" : "Range start";
        /// <summary>Provides get class name core.</summary>
        protected override string GetClassNameCore() => nameof(SliderRangeTrack);
        /// <summary>Provides get automation control type core.</summary>
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Slider;
        /// <summary>Provides get pattern.</summary>
        /// <summary>Provides is read only.</summary>
        public bool IsReadOnly => owner.IsReadOnly || !owner.IsEffectivelyEnabled;
        /// <summary>Provides minimum.</summary>
        public double Minimum => end ? Math.Min(Math.Max(owner.Minimum, owner.Maximum), owner.Value.Start + owner.MinimumDistance) : owner.Minimum;
        /// <summary>Provides maximum.</summary>
        public double Maximum => end ? Math.Max(owner.Minimum, owner.Maximum) : Math.Max(owner.Minimum, owner.Value.End - owner.MinimumDistance);
        /// <summary>Provides value.</summary>
        public double Value => end ? owner.Value.End : owner.Value.Start;
        /// <summary>Provides small change.</summary>
        public double SmallChange => owner.Step;
        /// <summary>Provides large change.</summary>
        public double LargeChange => owner.Step * 10;
        /// <summary>Provides set value.</summary>
        public void SetValue(double value)
        {
            if (!double.IsFinite(value) || value < Minimum || value > Maximum) throw new ArgumentOutOfRangeException(nameof(value));
            if (IsReadOnly) return;
            owner._endActive = end; owner.Begin(InputChangeSource.Programmatic); owner.Move(value); owner.Complete();
        }
    }
}

