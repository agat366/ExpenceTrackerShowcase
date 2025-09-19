using System.Globalization;
using Android.Runtime;
using Android.Text.Format;
using ExpenseTracker.Droid.Extensions;
using JetBrains.Annotations;
using MvvmCross.Converters;

namespace ExpenseTracker.Droid.Converters;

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
        return value.ToString(FormatStyleFlags.ShowDate | FormatStyleFlags.ShowTime);
    }
}
