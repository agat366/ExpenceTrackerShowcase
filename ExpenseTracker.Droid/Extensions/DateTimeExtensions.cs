using Android.Runtime;
using Android.Text.Format;

namespace ExpenseTracker.Droid.Extensions;

[Preserve(AllMembers = true)]
public static class DateTimeExtensions
{
    private static long ToUnixEpochMilliseconds(this DateTime dateTime)
    {
        return (long)dateTime.ToUniversalTime().Subtract(DateTime.UnixEpoch).TotalMilliseconds;
    }

    public static string ToString(this DateTime dateTime, FormatStyleFlags formatStyleFlags)
    {
        return DateUtils.FormatDateTime(
            Application.Context,
            dateTime.ToUnixEpochMilliseconds(),
            formatStyleFlags
        )!;
    }
}
