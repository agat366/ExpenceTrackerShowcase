using ExpenseTracker.Core.ViewModels;
using JetBrains.Annotations;
using MvvmCross.Navigation;
using MvvmCross.ViewModels;

namespace ExpenseTracker.Core;

[UsedImplicitly]
public sealed class AppStart : MvxAppStart
{
    public AppStart(IMvxApplication application, IMvxNavigationService navigationService)
        : base(application, navigationService)
    {
        /* Required constructor */
    }

    protected override Task NavigateToFirstViewModel(object? hint = null)
    {
        return NavigationService.Navigate<TransactionsViewModel>();
    }
}
