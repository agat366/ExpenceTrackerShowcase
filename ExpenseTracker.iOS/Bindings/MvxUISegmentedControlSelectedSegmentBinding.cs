using MvvmCross.Binding;
using MvvmCross.Binding.Bindings.Target;

namespace ExpenseTracker.iOS.Bindings;

public class MvxUISegmentedControlSelectedSegmentBinding : MvxTargetBinding<UISegmentedControl, int>
{
    public MvxUISegmentedControlSelectedSegmentBinding(UISegmentedControl target)
        : base(target)
    {
        target.ValueChanged += OnValueChanged;
    }

    private void OnValueChanged(object? sender, EventArgs e)
    {
        FireValueChanged((int)Target.SelectedSegment);
    }

    protected override void SetValue(int value)
    {
        Target.SelectedSegment = value;
    }

    public override MvxBindingMode DefaultMode => MvxBindingMode.TwoWay;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            Target.ValueChanged -= OnValueChanged;
        base.Dispose(disposing);
    }
}
