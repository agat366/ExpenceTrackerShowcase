using ExpenseTracker.Core.Services;
using JetBrains.Annotations;
using MvvmCross.Navigation;

namespace ExpenseTracker.Core.ViewModels;

/// <summary>
/// Is solely used for simplified connection between same ViewModel views.
/// In this very case it's used for the presentation of custom behavior on Android in contrast to editing "at place" implemented on iOS.
/// </summary>
[UsedImplicitly]
public sealed class TransactionEditViewModel : TransactionViewModel
{
    public TransactionEditViewModel(
        IMvxNavigationService navigation,
        IRealmContainer realmContainer,
        IUserInteractionService userInteractions
    )
        : base(navigation, realmContainer, userInteractions) { }
}
