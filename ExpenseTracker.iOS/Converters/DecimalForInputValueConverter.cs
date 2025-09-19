using System.Globalization;
using JetBrains.Annotations;
using MvvmCross.Converters;

namespace ExpenseTracker.iOS.Converters;

/// <summary>
/// Decimal converter to work together with MvxUITextFieldEditingDidEndTargetBinding
/// which operates with (decimal, string, string) tuples where (value, editor formatted value, editor preview value)
/// </summary>
[Preserve(AllMembers = true)]
[UsedImplicitly]
public sealed class DecimalForInputValueConverter
    : MvxValueConverter<decimal, (decimal, string, string)>
{
    private static readonly NSNumberFormatter CurrencyFormatter =
        new() { NumberStyle = NSNumberFormatterStyle.Currency, };

    protected override (decimal, string, string) Convert(
        decimal value,
        Type? targetType,
        object? parameter,
        CultureInfo? culture
    )
    {
        var preview = CurrencyFormatter.StringFromNumber(
            new NSDecimalNumber(value.ToString(CultureInfo.InvariantCulture))
        );
        var editor = FormatForEditor(value, culture);

        return (value, editor, preview);
    }

    private static string FormatForEditor(decimal value, CultureInfo? culture)
    {
        return value.ToString("F2", culture);
    }

    protected override decimal ConvertBack(
        (decimal, string, string) value,
        Type? targetType,
        object? parameter,
        CultureInfo? culture
    )
    {
        var (_, editor, _) = value;
        if (decimal.TryParse(editor, NumberStyles.AllowDecimalPoint, culture, out var result))
        {
            // doing parsing -> formatting -> parsing to make sure the finally parsed value is exact
            // representation of initially visible number.
            // for instance, "0.001" might get parsed to 0.001, but with further formatting
            // it will get reduced (through rounding) to 0, which will cause malfunction,
            // so just double-checking
            var formattedResult = FormatForEditor(result, culture);
            decimal.TryParse(formattedResult, NumberStyles.AllowDecimalPoint, culture, out result);

            return result;
        }

        return 0;
    }
}
