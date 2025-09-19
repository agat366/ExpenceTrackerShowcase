using System.Globalization;

namespace ExpenseTracker.iOS.Extensions;

[Preserve(AllMembers = true)]
public static class DateTimeExtensions
{
    public static string ToString(
        this DateTime dateTime,
        CultureInfo cultureInfo,
        NSDateFormatterStyle dateStyle,
        NSDateFormatterStyle timeStyle
    )
    {
        ArgumentNullException.ThrowIfNull(cultureInfo);

        var dateFormatter = new NSDateFormatter
        {
            DateStyle = dateStyle,
            TimeStyle = timeStyle,
            FormattingContext = NSFormattingContext.Standalone,
            Locale = cultureInfo.ToLocale(),
        };

        return dateFormatter.StringFor(dateTime.ToNSDate());
    }

    public static DateTime ToDateTime(this NSDate date)
    {
        DateTime reference = new DateTime(2001, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        var utcDateTime = reference.AddSeconds(date.SecondsSinceReferenceDate);
        return utcDateTime.ToLocalTime();
    }

    public static NSDate ToNSDate(this DateTime date)
    {
        DateTime reference = new DateTime(2001, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        var utcDateTime = date.ToUniversalTime();
        return NSDate.FromTimeIntervalSinceReferenceDate((utcDateTime - reference).TotalSeconds);
    }
}
