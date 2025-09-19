using Android.Runtime;
using AndroidX.RecyclerView.Widget;
using ExpenseTracker.Core.ViewModels;
using ExpenseTracker.Droid.Activities.Behavior;
using JetBrains.Annotations;
using MvvmCross.DroidX.RecyclerView;
using MvvmCross.Platforms.Android.Presenters.Attributes;
using MvvmCross.Platforms.Android.Views;

namespace ExpenseTracker.Droid.Activities;

[Preserve(AllMembers = true)]
[Activity(Label = "Transactions", Theme = "@style/MyActivityTheme")]
[MvxActivityPresentation]
[UsedImplicitly]
public sealed class TransactionsActivity : MvxActivity<TransactionsViewModel>
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        SetContentView(Resource.Layout.activity_transactions);

        var toolbar = FindViewById<AndroidX.AppCompat.Widget.Toolbar>(
            Resource.Id.transactionToolbar
        );
        SetSupportActionBar(toolbar);

        // adding swipe-to-left behavior for the table items
        var recyclerView = FindViewById<MvxRecyclerView>(Resource.Id.transactionsRecyclerView);
        var itemTouchHelper = new ItemTouchHelper(
            new SwipeToDeleteCallback(
                recyclerView.GetAdapter(),
                (position) =>
                {
                    var itemsArray = ViewModel.Items.ToArray();
                    if (position >= 0 && position < itemsArray.Length)
                    {
                        var item = itemsArray[position];
                        ViewModel.DeleteCommand.Execute(item);
                    }
                }
            )
        );
        itemTouchHelper.AttachToRecyclerView(recyclerView);
    }
}
