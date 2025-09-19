using ExpenseTracker.Core.Services;
using MvvmCross;
using MvvmCross.IoC;
using MvvmCross.ViewModels;

namespace ExpenseTracker.Core;

public sealed class App : MvxApplication
{
    public override void Initialize()
    {
        base.Initialize();

        Mvx.IoCProvider.LazyConstructAndRegisterSingleton<IRealmContainer, RealmContainer>();

        RegisterCustomAppStart<AppStart>();
    }
}
