using Google.Android.Material.Button;
using MvvmCross.Binding;
using MvvmCross.Platforms.Android.Binding.Target;

namespace ExpenseTracker.Droid.Bindings;

/// <summary>
/// Handles binding for MaterialButton as Checked property changes don't trigger ViewModel value changes. (Unsupported by MvvmCross by default).
/// </summary>
public class MaterialButtonCheckedTargetBinding : MvxAndroidTargetBinding
{
    private readonly MaterialButton _button;

    public MaterialButtonCheckedTargetBinding(MaterialButton button)
        : base(button)
    {
        _button = button;
        _button.CheckedChange += OnCheckedChange;
    }

    private void OnCheckedChange(object sender, MaterialButton.CheckedChangeEventArgs e)
    {
        FireValueChanged(e.P1);
    }

    protected override void SetValueImpl(object target, object value)
    {
        _button.Checked = (bool)value;
    }

    public override Type TargetValueType => typeof(bool);
    public override MvxBindingMode DefaultMode => MvxBindingMode.TwoWay;

    protected override void Dispose(bool isDisposing)
    {
        if (isDisposing)
            _button.CheckedChange -= OnCheckedChange;
        base.Dispose(isDisposing);
    }
}
