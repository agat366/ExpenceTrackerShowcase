using System.Windows.Input;
using ExpenseTracker.Core.Models;
using ExpenseTracker.Core.Services;
using ExpenseTracker.Core.ViewModels.Data;
using ExpenseTracker.Core.ViewModels.Extras;
using Fedandburk.Common.Extensions;
using JetBrains.Annotations;
using MvvmCross.Commands;
using MvvmCross.Navigation;
using MvvmCross.ViewModels;

namespace ExpenseTracker.Core.ViewModels;

[UsedImplicitly]
public sealed class TransactionsViewModel : MvxViewModel
{
    private readonly IMvxNavigationService _navigationService;
    private readonly IRealmContainer _realmContainer;
    private readonly IUserInteractionService _userInteractions;

    public ICommand ShowCommand { get; }
    public ICommand CreateItemCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }

    public IEnumerable<TransactionModelProxy> Items { get; private set; }

    public TransactionsViewModel(
        IMvxNavigationService navigationService,
        IRealmContainer realmContainer,
        IUserInteractionService userInteractions
    )
    {
        _navigationService = navigationService;
        _realmContainer = realmContainer;
        _userInteractions = userInteractions;

        ShowCommand = new MvxAsyncCommand<TransactionModelProxy>(ShowAsync);
        CreateItemCommand = new MvxAsyncCommand<string>(CreateItemAsync);
        EditCommand = new MvxAsyncCommand<TransactionModelProxy>(EditAsync);
        DeleteCommand = new MvxAsyncCommand<TransactionModelProxy>(DeleteAsync);

        Items = [];
    }

    private Task ShowAsync(TransactionModelProxy? item, CancellationToken cancellationToken)
    {
        if (item == null)
        {
            return Task.CompletedTask;
        }

        var parameter = new TransactionNavigationParameter(item.Id);

        return _navigationService.Navigate<TransactionViewModel, TransactionNavigationParameter>(
            parameter,
            cancellationToken: cancellationToken
        );
    }

    private Task EditAsync(TransactionModelProxy item)
    {
        var parameter = new TransactionNavigationParameter(item.Id, true);
        return _navigationService.Navigate<TransactionViewModel, TransactionNavigationParameter>(
            parameter
        );
    }

    private Task CreateItemAsync(string? param, CancellationToken cancellationToken)
    {
        var parameter = new TransactionNavigationParameter();

        // is used for the custom situation to present "odd" behavior on Android in contrast to iOS.
        // instead of standard editing "in place", it's going to open a separate view for editing.
        if (param == "external")
        {
            return _navigationService.Navigate<
                TransactionEditViewModel,
                TransactionNavigationParameter
            >(parameter, cancellationToken: cancellationToken);
        }

        return _navigationService.Navigate<TransactionViewModel, TransactionNavigationParameter>(
            parameter,
            cancellationToken: cancellationToken
        );
    }

    private async Task DeleteAsync(TransactionModelProxy? item)
    {
        if (item == null)
            return;

        if (
            !await _userInteractions.ShowConfirm(
                "Delete",
                "Are you sure you want to delete this transaction?",
                "Delete",
                "Cancel",
                true
            )
        )
            return;

        var transaction = _realmContainer.Realm.Find<TransactionModel>(item.Id);

        if (transaction != null)
        {
            try
            {
                await _realmContainer.Realm.WriteAsync(() =>
                {
                    _realmContainer.Realm.Remove(transaction);
                });
            }
            catch (Exception e)
            {
                await _userInteractions.ShowAlert("Cannot delete the item", e.Message);
            }
        }
    }

    public override void ViewCreated()
    {
        base.ViewCreated();

        Items = _realmContainer
            .Realm.All<TransactionModel>()
            .OrderByDescending(item => item.Date)
            .ObservableSelect(item => new TransactionModelProxy(item));
    }
}
