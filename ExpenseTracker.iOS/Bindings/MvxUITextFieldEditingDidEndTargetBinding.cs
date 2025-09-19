using System.Globalization;
using ExpenseTracker.iOS.Converters;
using MvvmCross.Binding;
using MvvmCross.Binding.Bindings.Target;

namespace ExpenseTracker.iOS.Bindings;

/// <summary>
/// Decimal converter to work together with DecimalForInputValueConverter
/// which operates with (decimal, string, string) tuples where (value, editor formatted value, editor preview value)
/// </summary>
public class MvxUITextFieldEditingDidEndTargetBinding
    : MvxTargetBinding<UITextField, (decimal, string, string)>
{
    private bool _isFocused = false;
    private decimal _value = 0;
    private string _formattedValueForEditor = "";
    private string _formattedValueForPreview = "";

    public MvxUITextFieldEditingDidEndTargetBinding(UITextField target)
        : base(target)
    {
        target.EditingDidBegin += OnEditingDidBegin;
        target.EditingDidEnd += OnEditingDidEnd;
        target.EditingChanged += OnEditingChanged;
    }

    private void OnEditingDidBegin(object? sender, EventArgs e)
    {
        _isFocused = true;
        if (_value == 0)
            Target.Text = "";
        else
            Target.Text = _formattedValueForEditor;
    }

    private void OnEditingChanged(object? sender, EventArgs e)
    {
        // caching preview value on changing
        // for instance, if it will be entered 0.001, actual parsed value
        // might be 0 (dependently on the converter) and it will get parsed back as "0.00"
        var converter = new DecimalForInputValueConverter();
        var valueToParse = (0m, Target?.Text, ""); // 0 is for the converter compatibility
        var valueParsed = (decimal)
            converter.ConvertBack(valueToParse, null, null, CultureInfo.CurrentCulture);
        (_value, _formattedValueForEditor, _formattedValueForPreview) = ((decimal, string, string))
            converter.Convert(valueParsed, null, null, CultureInfo.CurrentCulture);

        FireValueChanged(valueToParse);
    }

    void OnEditingDidEnd(object? sender, EventArgs e)
    {
        Target.Text = _formattedValueForPreview;
        _isFocused = false;
    }

    protected override void SetValue((decimal, string, string) value)
    {
        (_value, _formattedValueForEditor, _formattedValueForPreview) = value;

        // not accepting the value (formatting) change during editing
        // as this suppose to be the same decimal value but with formatting
        // which we don't need to apply during typing
        if (_isFocused)
            return;

        Target.Text = _formattedValueForPreview;
    }

    public override MvxBindingMode DefaultMode => MvxBindingMode.TwoWay;

    protected override void Dispose(bool disposing)
    {
        if (disposing && Target != null)
        {
            Target.EditingDidBegin -= OnEditingDidBegin;
            Target.EditingChanged -= OnEditingChanged;
            Target.EditingDidEnd -= OnEditingDidEnd;
        }

        base.Dispose(disposing);
    }
}
