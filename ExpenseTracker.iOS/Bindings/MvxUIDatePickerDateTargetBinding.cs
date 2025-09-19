using ExpenseTracker.iOS.Extensions;
using MvvmCross.Binding;
using MvvmCross.Binding.Bindings.Target;
using MvvmCross.Platforms.Ios;

namespace ExpenseTracker.iOS.Bindings;

public class MvxUIDatePickerDateTargetBinding : MvxTargetBinding<UIDatePicker, DateTime>
{
    public MvxUIDatePickerDateTargetBinding(UIDatePicker target)
        : base(target)
    {
        target.ValueChanged += OnValueChanged;
    }

    private void OnValueChanged(object? sender, EventArgs e)
    {
        FireValueChanged(Target.Date.ToDateTime());
    }

    protected override void SetValue(DateTime value)
    {
        Target.SetDate(DateTimeExtensions.ToNSDate(value), animated: false);
    }

    public override MvxBindingMode DefaultMode => MvxBindingMode.TwoWay;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            Target.ValueChanged -= OnValueChanged;
        base.Dispose(disposing);
    }
}
