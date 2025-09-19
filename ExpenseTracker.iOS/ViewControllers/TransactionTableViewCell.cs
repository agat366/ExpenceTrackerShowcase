using ExpenseTracker.Core.ViewModels;
using ExpenseTracker.Core.ViewModels.Data;
using ExpenseTracker.iOS.Converters;
using JetBrains.Annotations;
using MvvmCross.Binding.BindingContext;
using MvvmCross.Platforms.Ios.Binding.Views;
using ObjCRuntime;

namespace ExpenseTracker.iOS.ViewControllers;

[Preserve(AllMembers = true)]
[UsedImplicitly]
public partial class TransactionTableViewCell : MvxTableViewCell
{
    public static readonly NSString Identifier = new(nameof(TransactionTableViewCell));

    public TransactionTableViewCell(NativeHandle handle)
        : base(handle)
    {
        /* Required constructor */
    }

    public override void AwakeFromNib()
    {
        base.AwakeFromNib();

        this.DelayBind(InitBindings);
    }

    private void InitBindings()
    {
        var set = this.CreateBindingSet<TransactionTableViewCell, TransactionItemViewModel>();
        set.Bind(_dateLabel).To(vm => vm.Date).WithConversion<DateTimeToStringValueConverter>();
        set.Bind(_amountLabel).To(vm => vm.Amount).WithConversion<AmountToCurrencyValueConverter>();
        set.Bind(_amountLabel)
            .For(v => v.TextColor)
            .To(vm => vm.Type)
            .WithConversion<TransactionTypeToColorValueConverter>();
        set.Bind(_categoryLabel).To(vm => vm.Category);
        set.Apply();
    }
}
