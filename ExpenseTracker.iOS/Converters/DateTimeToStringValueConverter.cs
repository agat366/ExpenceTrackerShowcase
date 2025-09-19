using System.Globalization;
using ExpenseTracker.iOS.Extensions;
using JetBrains.Annotations;
using MvvmCross.Converters;

namespace ExpenseTracker.iOS.Converters;

[Preserve(AllMembers = true)]
[UsedImplicitly]
public sealed class DateTimeToStringValueConverter : MvxValueConverter<DateTime, string>
{
    protected override string Convert(
        DateTime value,
        Type? targetType,
        object? parameter,
        CultureInfo? culture
    )
    {
        return value.ToString(
            culture ?? CultureInfo.CurrentUICulture,
            NSDateFormatterStyle.Short,
            NSDateFormatterStyle.Medium
        );
    }

    protected override DateTime ConvertBack(
        string value,
        Type? targetType,
        object? parameter,
        CultureInfo? culture
    )
    {
        if (
            DateTime.TryParse(
                value,
                culture ?? CultureInfo.CurrentUICulture,
                DateTimeStyles.None,
                out var result
            )
        )
        {
            return result;
        }
        return default;
    }
}
