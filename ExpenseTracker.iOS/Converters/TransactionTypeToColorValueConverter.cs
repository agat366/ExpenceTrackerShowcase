using System.Globalization;
using ExpenseTracker.Core.Models;
using JetBrains.Annotations;
using MvvmCross.Converters;

namespace ExpenseTracker.iOS.Converters;

[Preserve(AllMembers = true)]
[UsedImplicitly]
public sealed class TransactionTypeToColorValueConverter
    : MvxValueConverter<TransactionType, UIColor>
{
    protected override UIColor Convert(
        TransactionType value,
        Type? targetType,
        object? parameter,
        CultureInfo? culture
    )
    {
        return value switch
        {
            TransactionType.Income => UIColor.SystemGreen,
            TransactionType.Expense => UIColor.SystemRed,
            _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
        };
    }
}
