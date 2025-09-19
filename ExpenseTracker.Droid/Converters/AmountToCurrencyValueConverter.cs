using System.Globalization;
using Android.Runtime;
using Java.Text;
using JetBrains.Annotations;
using MvvmCross.Converters;

namespace ExpenseTracker.Droid.Converters;

[Preserve(AllMembers = true)]
[UsedImplicitly]
public sealed class AmountToCurrencyValueConverter : MvxValueConverter<decimal, string>
{
    private static readonly NumberFormat NumberFormat = NumberFormat.GetCurrencyInstance(
        Application.Context.Resources!.Configuration!.Locales.Get(0)!
    );

    protected override string Convert(
        decimal value,
        Type? targetType,
        object? parameter,
        CultureInfo? culture
    )
    {
        return NumberFormat.Format((double)value);
    }
}
