using ExpenseTracker.Core;
using ExpenseTracker.Core.Logging;
using ExpenseTracker.Core.Services;
using ExpenseTracker.iOS.Bindings;
using ExpenseTracker.iOS.Services;
using Microsoft.Extensions.Logging;
using MvvmCross;
using MvvmCross.Binding.Bindings.Target.Construction;
using MvvmCross.IoC;
using MvvmCross.Platforms.Ios.Core;

namespace ExpenseTracker.iOS;

[Foundation.Preserve(AllMembers = true)]
public sealed class Setup : MvxIosSetup<App>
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

        registry.RegisterCustomBindingFactory<UISegmentedControl>(
            "SelectedSegment",
            sc => new MvxUISegmentedControlSelectedSegmentBinding(sc)
        );

        registry.RegisterCustomBindingFactory<UIDatePicker>(
            "Date",
            sc => new MvxUIDatePickerDateTargetBinding(sc)
        );

        registry.RegisterCustomBindingFactory<UITextField>(
            "TextOnEdited",
            tf => new MvxUITextFieldEditingDidEndTargetBinding(tf)
        );
    }

    protected override void InitializeLastChance(IMvxIoCProvider iocProvider)
    {
        Mvx.IoCProvider.LazyConstructAndRegisterSingleton<
            IUserInteractionService,
            IosUserInteractionService
        >();

        base.InitializeLastChance(iocProvider);
    }
}
