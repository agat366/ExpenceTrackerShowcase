using Android.Graphics;
using Android.Runtime;
using AndroidX.Core.Content;
using ExpenseTracker.Core.ViewModels;
using JetBrains.Annotations;
using MvvmCross.Platforms.Android.Presenters.Attributes;
using MvvmCross.Platforms.Android.Views;

namespace ExpenseTracker.Droid.Activities;

[Preserve(AllMembers = true)]
[Activity(Label = "Transaction", Theme = "@style/MyActivityTheme")]
[MvxActivityPresentation]
[UsedImplicitly]
public sealed class TransactionActivity : MvxActivity<TransactionViewModel>
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        SetContentView(Resource.Layout.activity_transaction);

        var toolbar = FindViewById<AndroidX.AppCompat.Widget.Toolbar>(
            Resource.Id.transactionToolbar
        );
        SetSupportActionBar(toolbar);

        // handling Back Button
        var drawable = ContextCompat.GetDrawable(this, Resource.Drawable.abc_ic_ab_back_material);
        toolbar.NavigationIcon = drawable;
        drawable.SetColorFilter(Color.White, PorterDuff.Mode.SrcIn);
        toolbar.NavigationClick += (s, e) => OnBackPressed();
    }
}
