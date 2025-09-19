using System.ComponentModel;
using ExpenseTracker.Core.Models;
using MvvmCross.ViewModels;
using MvvmCross.WeakSubscription;

namespace ExpenseTracker.Core.ViewModels.Data;

/// <summary>
/// A wrapper around TransactionModel to be used for presentation only for reflecting the entity broadcasted changes.
/// As a standard ViewModel for TransactionItem should be used TransactionItemViewModel instead.
/// </summary>
public sealed class TransactionModelProxy : MvxNotifyPropertyChanged, IDisposable
{
    private readonly TransactionModel _transaction;
    private readonly IDisposable _transactionSubscription;

    internal Guid Id => _transaction.Id;

    public DateTime Date => _transaction.Date.LocalDateTime;
    public decimal Amount => _transaction.Amount;
    public TransactionType Type => _transaction.Type;
    public string Category =>
        string.IsNullOrWhiteSpace(_transaction.Category) ? "No category" : _transaction.Category;

    internal TransactionModelProxy(TransactionModel item)
    {
        _transaction = item ?? throw new ArgumentNullException(nameof(item));

        _transactionSubscription = item.WeakSubscribe(OnTransactionPropertyChanged);
    }

    private void OnTransactionPropertyChanged(object? _, PropertyChangedEventArgs e)
    {
        RaisePropertyChanged(e.PropertyName);
    }

    public void Dispose()
    {
        _transactionSubscription.Dispose();
    }
}
