using System.Globalization;
using Android.Runtime;
using JetBrains.Annotations;
using MvvmCross.Converters;

namespace ExpenseTracker.Droid.Converters;

/// <summary>
/// A custom converter created specifically for MaterialButton (two-state) binding.
/// In case of more options, more complicated logic should be implemented.
/// </summary>
[Preserve(AllMembers = true)]
[UsedImplicitly]
public class IntToCheckedValueConverter : MvxValueConverter<int, bool>
{
    protected override bool Convert(
        int value,
        Type targetType,
        object parameter,
        CultureInfo culture
    )
        // long, as MvvmCross parses integer parameters as long
        =>
        value == (long)parameter;

    protected override int ConvertBack(
        bool value,
        Type targetType,
        object parameter,
        CultureInfo culture
    )
        // if the button active, then passing its parameter value (0 or 1) otherwise vise versa (1 or 0)
        =>
        (int)(value ? (long)parameter : Math.Abs((long)parameter - 1));
}
