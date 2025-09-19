using ExpenseTracker.Core.ViewModels;
using ExpenseTracker.Core.ViewModels.Data;
using MvvmCross.Platforms.Ios.Binding.Views;

namespace ExpenseTracker.iOS.Controls;

public class TransactionTableActionEventArgs<T> : EventArgs
{
    public T Item { get; }
    public bool Unconditional { get; }

    public TransactionTableActionEventArgs(T item, bool unconditional)
    {
        Item = item;
        Unconditional = unconditional;
    }
}

public class TransactionsTableDataSource : MvxStandardTableViewSource
{
    public event EventHandler<TransactionTableActionEventArgs<TransactionModelProxy>>? OnEditing;
    public event EventHandler<TransactionTableActionEventArgs<TransactionModelProxy>>? OnDeleting;

    public TransactionsTableDataSource(UITableView tableView, NSString cellIdentifier)
        : base(tableView, cellIdentifier) { }

    public override UISwipeActionsConfiguration GetLeadingSwipeActionsConfiguration(
        UITableView tableView,
        NSIndexPath indexPath
    )
    {
        // fast switching to editing on swap to the right
        var editAction = UIContextualAction.FromContextualActionStyle(
            UIContextualActionStyle.Normal,
            "Edit",
            (action, view, completionHandler) =>
            {
                var dataItem = (TransactionModelProxy)GetItemAt(indexPath);

                OnEditing?.Invoke(
                    this,
                    new TransactionTableActionEventArgs<TransactionModelProxy>(dataItem, false)
                );
                completionHandler(true);
            }
        );

        editAction.BackgroundColor = UIColor.SystemTeal;

        var config = UISwipeActionsConfiguration.FromActions([editAction]);
        config.PerformsFirstActionWithFullSwipe = true;
        return config;
    }

    public override UISwipeActionsConfiguration? GetTrailingSwipeActionsConfiguration(
        UITableView tableView,
        NSIndexPath indexPath
    )
    {
        // delete request on swap to the left
        var deleteAction = UIContextualAction.FromContextualActionStyle(
            UIContextualActionStyle.Destructive,
            "Delete",
            (action, view, completionHandler) =>
            {
                var dataItem = GetItemAt(indexPath) as TransactionModelProxy;
                if (dataItem == null)
                    throw new FormatException(
                        $"Row item of unexpected format. {nameof(TransactionModelProxy)} expected."
                    );

                OnDeleting?.Invoke(
                    this,
                    new TransactionTableActionEventArgs<TransactionModelProxy>(dataItem, false)
                );
                completionHandler(true);
            }
        );

        var config = UISwipeActionsConfiguration.FromActions([deleteAction]);
        config.PerformsFirstActionWithFullSwipe = true;
        return config;
    }
}
