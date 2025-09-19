using System.Drawing;
using System.Globalization;
using Android.Runtime;
using ExpenseTracker.Core.Models;
using JetBrains.Annotations;
using MvvmCross.Plugin.Color;

namespace ExpenseTracker.Droid.Converters;

[Preserve(AllMembers = true)]
[UsedImplicitly]
public sealed class TransactionTypeToColorValueConverter : MvxColorValueConverter<TransactionType>
{
    protected override Color Convert(TransactionType value, object? parameter, CultureInfo? culture)
    {
        return value switch
        {
            TransactionType.Income => Color.Green,
            TransactionType.Expense => Color.Red,
            _ => throw new ArgumentOutOfRangeException(nameof(value), value, null),
        };
    }
}
