using System.Globalization;
using JetBrains.Annotations;
using MvvmCross.Converters;

namespace ExpenseTracker.iOS.Converters;

[Preserve(AllMembers = true)]
[UsedImplicitly]
public sealed class AmountToCurrencyValueConverter : MvxValueConverter<decimal, string>
{
    private static readonly NSNumberFormatter NumberFormatter =
        new() { NumberStyle = NSNumberFormatterStyle.Currency };

    protected override string Convert(
        decimal value,
        Type? targetType,
        object? parameter,
        CultureInfo? culture
    )
    {
        return NumberFormatter.StringFromNumber(NSNumber.FromFloat((float)value));
    }
}
