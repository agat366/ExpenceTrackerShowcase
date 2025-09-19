using Android.Runtime;
using ExpenseTracker.Core;
using ExpenseTracker.Core.Logging;
using ExpenseTracker.Core.Services;
using ExpenseTracker.Droid.Bindings;
using ExpenseTracker.Droid.Services;
using Google.Android.Material.Button;
using JetBrains.Annotations;
using Microsoft.Extensions.Logging;
using MvvmCross;
using MvvmCross.Binding.Bindings.Target.Construction;
using MvvmCross.IoC;
using MvvmCross.Platforms.Android.Core;

namespace ExpenseTracker.Droid;

[Android.Runtime.Preserve(AllMembers = true)]
[UsedImplicitly]
public sealed class Setup : MvxAndroidSetup<App>
{
    protected override ILoggerProvider CreateLogProvider()
    {
        return LoggerConfigurationHelper.CreateLoggerProvider();
    }

    protected override ILoggerFactory CreateLogFactory()
    {
        return LoggerConfigurationHelper.CreateLoggerFactory();
    }

    protected override void FillTargetFactories(IMvxTargetBindingFactoryRegistry registry)
    {
        base.FillTargetFactories(registry);

        registry.RegisterCustomBindingFactory<MaterialButton>(
            "Checked",
            button => new MaterialButtonCheckedTargetBinding(button)
        );
    }

    protected override void InitializeLastChance(IMvxIoCProvider iocProvider)
    {
        Mvx.IoCProvider.RegisterSingleton<IUserInteractionService>(
            new AndroidUserInteractionsService()
        );

        base.InitializeLastChance(iocProvider);
    }
}
