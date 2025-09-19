using System.Globalization;

namespace ExpenseTracker.iOS.Extensions;

[Preserve(AllMembers = true)]
public static class CultureInfoExtensions
{
    public static NSLocale ToLocale(this CultureInfo cultureInfo)
    {
        ArgumentNullException.ThrowIfNull(cultureInfo);

        return new NSLocale(cultureInfo.Name.Replace("-", "_"));
    }
}
