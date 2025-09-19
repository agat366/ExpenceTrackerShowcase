using ExpenseTracker.Core.Models;
using MvvmCross.ViewModels;

namespace ExpenseTracker.Core.ViewModels.Data;

/// <summary>
/// As a standard ViewModel for TransactionItem to be used for editing and presentation bindings.
/// </summary>
public class TransactionItemViewModel : MvxViewModel
{
    private DateTime _date;
    private decimal _amount;
    private TransactionType _type;
    private string? _category;

    public DateTime Date
    {
        get => _date;
        set => SetProperty(ref _date, value);
    }

    public decimal Amount
    {
        get => _amount;
        set => SetProperty(ref _amount, value);
    }

    public TransactionType Type
    {
        get => _type;
        set => SetProperty(ref _type, value);
    }

    public string? Category
    {
        get => _category;
        set => SetProperty(ref _category, value);
    }
}
