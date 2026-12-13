using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;

namespace AvaloniaControls.Kit.Controls;

/// <summary>Provides rating. automation.</summary>
public partial class Rating
{
    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new RatingPeer(this);
    private sealed class RatingPeer(Rating owner) : ControlAutomationPeer(owner), IRangeValueProvider
    {
        /// <summary>Provides get class name core.</summary>
        protected override string GetClassNameCore() => nameof(Rating);
        /// <summary>Provides get automation control type core.</summary>
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Slider;
        /// <summary>Provides get pattern.</summary>
        /// <summary>Provides is read only.</summary>
        public bool IsReadOnly => owner.IsReadOnly || !owner.IsEffectivelyEnabled;
        /// <summary>Provides minimum.</summary>
        public double Minimum => 0;
        /// <summary>Provides maximum.</summary>
        public double Maximum => owner.Maximum;
        /// <summary>Provides value.</summary>
        public double Value => owner.Value;
        /// <summary>Provides small change.</summary>
        public double SmallChange => owner.RatingStep;
        /// <summary>Provides large change.</summary>
        public double LargeChange => 1;
        /// <summary>Provides set value.</summary>
        public void SetValue(double value)
        { if (!double.IsFinite(value) || value < Minimum || value > Maximum) throw new ArgumentOutOfRangeException(nameof(value)); if (!IsReadOnly) owner.SetRating(value); }
    }
}

