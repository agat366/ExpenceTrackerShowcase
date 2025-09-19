using ExpenseTracker.Core.ViewModels;
using ExpenseTracker.iOS.Controls;
using JetBrains.Annotations;
using MvvmCross.Platforms.Ios.Presenters.Attributes;
using MvvmCross.Platforms.Ios.Views;
using ObjCRuntime;

namespace ExpenseTracker.iOS.ViewControllers;

[Preserve(AllMembers = true)]
[MvxFromStoryboard("Main")]
[MvxRootPresentation(WrapInNavigationController = true)]
[UsedImplicitly]
public partial class TransactionsViewController : MvxTableViewController<TransactionsViewModel>
{
    public TransactionsViewController(NativeHandle handle)
        : base(handle)
    {
        /* Required constructor */
    }

    public override void ViewDidLoad()
    {
        base.ViewDidLoad();

        NavigationController!.NavigationBar.PrefersLargeTitles = true;

        var transactionsSource = new TransactionsTableDataSource(
            TableView,
            TransactionTableViewCell.Identifier
        );

        TableView.Source = transactionsSource;

        transactionsSource.OnEditing += (sender, args) => ViewModel.EditCommand.Execute(args.Item);
        transactionsSource.OnDeleting += (sender, args) =>
            ViewModel.DeleteCommand.Execute(args.Item);

        var addButton = new UIBarButtonItem(UIBarButtonSystemItem.Add);
        NavigationItem.RightBarButtonItem = addButton;

        var set = CreateBindingSet();
        set.Bind(addButton).To(vm => vm.CreateItemCommand);
        set.Bind(transactionsSource).To(vm => vm.Items);
        set.Bind(transactionsSource).For(v => v.SelectionChangedCommand).To(vm => vm.ShowCommand);
        set.Apply();
    }
}
