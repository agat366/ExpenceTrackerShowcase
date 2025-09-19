using System.Globalization;
using Android.Runtime;
using JetBrains.Annotations;
using MvvmCross.Converters;

namespace ExpenseTracker.Droid.Converters;

[Preserve(AllMembers = true)]
[UsedImplicitly]
public sealed class DecimalValueConverter : MvxValueConverter<decimal, string>
{
    protected override string Convert(
        decimal value,
        Type targetType,
        object parameter,
        CultureInfo culture
    )
    {
        return value.ToString(culture);
    }

    // used simplified formatting to prevent permanent update requests on value entering.
    // in Android app (in contrast to iOS) the logic is much simplified and not fully ideal from UIX perspective.

    /*protected override string Convert(
        decimal value,
        Type? targetType,
        object? parameter,
        CultureInfo? culture
    )
    {
        return value.ToString("F2", culture);
    }*/

    protected override decimal ConvertBack(
        string value,
        Type? targetType,
        object? parameter,
        CultureInfo? culture
    )
    {
        if (decimal.TryParse(value, NumberStyles.Number, culture, out var result))
            return result;

        return 0;
    }
}
