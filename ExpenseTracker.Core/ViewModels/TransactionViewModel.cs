using System.ComponentModel;
using System.Windows.Input;
using ExpenseTracker.Core.Models;
using ExpenseTracker.Core.Services;
using ExpenseTracker.Core.ViewModels.Data;
using ExpenseTracker.Core.ViewModels.Extras;
using JetBrains.Annotations;
using MvvmCross.Commands;
using MvvmCross.Navigation;
using MvvmCross.ViewModels;
using MvvmCross.WeakSubscription;

namespace ExpenseTracker.Core.ViewModels;

[UsedImplicitly]
public class TransactionViewModel : MvxViewModel<TransactionNavigationParameter>
{
    private readonly IMvxNavigationService _navigation;
    private readonly IRealmContainer _realmContainer;
    private readonly IUserInteractionService _userInteractions;

    public ICommand RequestEditingCommand { get; } // used to switch the ViewModel into editing "in place" mode (in contrast to doing that in separate ViewModel)
    public ICommand SaveCommand { get; }

    // for the presentation of custom behavior in Android within current test task
    public ICommand EditExternalCommand { get; set; }

    private MvxNotifyPropertyChangedEventSubscription? _transactionSubscription;

    #region ViewModel Properties

    private TransactionItemViewModel? _transaction;
    private Guid? _id;
    private bool _isEditing;
    private bool _isBusy;
    private IEnumerable<string> _categories = [];

    private Guid? Id
    {
        get => _id;
        set
        {
            SetProperty(ref _id, value);
            RaisePropertyChanged(nameof(IsNew));
        }
    }

    public TransactionItemViewModel? Transaction
    {
        get => _transaction;
        set => SetProperty(ref _transaction, value);
    }

    public bool IsNew => Id == null || Id == Guid.Empty;

    public bool IsEditing
    {
        get => _isEditing;
        set => SetProperty(ref _isEditing, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public IEnumerable<string> Categories
    {
        get => _categories;
        set => SetProperty(ref _categories, value);
    }

    #endregion

    public TransactionViewModel(
        IMvxNavigationService navigation,
        IRealmContainer realmContainer,
        IUserInteractionService userInteractions
    )
    {
        _navigation = navigation;
        _realmContainer = realmContainer;
        _userInteractions = userInteractions;

        RequestEditingCommand = new MvxCommand(RequestEditing);
        // requests editing in separate ViewModel. used only for custom presentation of this test-task
        EditExternalCommand = new MvxAsyncCommand(OpenEditExternally);
        SaveCommand = new MvxAsyncCommand(SaveAsync);
    }

    private void RequestEditing()
    {
        IsEditing = true;
    }

    private Task OpenEditExternally(CancellationToken cancellationToken)
    {
        var parameter = new TransactionNavigationParameter(Id, true);

        return _navigation.Navigate<TransactionEditViewModel, TransactionNavigationParameter>(
            parameter,
            cancellationToken: cancellationToken
        );
    }

    private async Task SaveAsync()
    {
        if (Transaction == null)
            return; // barely possible. just in case

        if (Transaction.Amount <= 0)
        {
            await _userInteractions.ShowAlert(null, "Please enter correct amount.");
            return;
        }

        IsBusy = true;

        try
        {
            TransactionModel transaction = null;
            if (!IsNew)
            {
                transaction = _realmContainer.Realm.Find<TransactionModel>(Id);
            }

            if (transaction == null)
            {
                await _realmContainer.Realm.WriteAsync(() =>
                {
                    var transaction = new TransactionModel
                    {
                        Id = Guid.NewGuid(),
                        Date = new DateTimeOffset(Transaction.Date),
                        Category = Transaction.Category,
                        Type = Transaction.Type,
                        Amount = Transaction.Amount,
                    };

                    _realmContainer.Realm.Add(transaction);
                });
            }
            else
            {
                using var trans = await _realmContainer.Realm.BeginWriteAsync();
                // the transaction type can't be changed on editing
                transaction.Date = Transaction.Date;
                transaction.Category = Transaction.Category;
                transaction.Amount = Transaction.Amount;
                await trans.CommitAsync();
            }

#if DEBUG
            await Task.Delay(1000); // simulating processing
#endif

            await _navigation.Close(this);
        }
        catch (Exception e)
        {
            await _userInteractions.ShowAlert("Cannot save the item", e.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    public override Task Initialize()
    {
        Categories = _realmContainer.GetTransactionCategories();

        return base.Initialize();
    }

    public override void Prepare(TransactionNavigationParameter parameter)
    {
        Id = parameter.Id;
        IsEditing = parameter.IsEditing;

        if (IsNew)
        {
            Transaction = new TransactionItemViewModel
            {
                Type = TransactionType.Expense,
                Date = DateTime.Now,
            };
            IsEditing = true; // editing mode if new transaction
        }
        else
        {
            var transaction = _realmContainer.Realm.Find<TransactionModel>(Id);
            if (transaction != null)
            {
                Transaction = new TransactionItemViewModel
                {
                    Date = transaction.Date.LocalDateTime,
                    Amount = transaction.Amount,
                    Type = transaction.Type,
                    Category = transaction.Category,
                };

                // this update logic is not fully reliable and should be refactored to service-based notification
                // about the entity changes to get reflected on the UI
                _transactionSubscription = transaction?.WeakSubscribe(
                    OnTransactionEntityPropertyChanged
                );
            }
        }
    }

    private void OnTransactionEntityPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        var transaction = (TransactionModel)sender;

        // Transaction.Type can't be changed on editing (on creation only)

        if (e.PropertyName == nameof(TransactionModel.Amount))
            Transaction.Amount = transaction.Amount;
        else if (e.PropertyName == nameof(TransactionModel.Category))
            Transaction.Category = transaction.Category;
        else if (e.PropertyName == nameof(TransactionModel.Date))
            Transaction.Date = transaction.Date.LocalDateTime;
    }

    public override void ViewDestroy(bool viewFinishing = true)
    {
        base.ViewDestroy(viewFinishing);

        _transactionSubscription?.Dispose();
        _transactionSubscription = null;

        if (!viewFinishing)
        {
            return;
        }
    }
}
