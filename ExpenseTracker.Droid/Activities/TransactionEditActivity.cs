using Android.Content;
using Android.Graphics;
using Android.Runtime;
using Android.Util;
using AndroidX.Core.Content;
using ExpenseTracker.Core.ViewModels;
using Google.Android.Material.TextField;
using JetBrains.Annotations;
using MvvmCross.Platforms.Android.Presenters.Attributes;
using MvvmCross.Platforms.Android.Views;

namespace ExpenseTracker.Droid.Activities;

[Preserve(AllMembers = true)]
[Activity(Label = "Edit Transaction", Theme = "@style/MyActivityTheme")]
[MvxActivityPresentation]
[UsedImplicitly]
public sealed class TransactionEditActivity : MvxActivity<TransactionEditViewModel>
{
    // to prevent opening of the category picker multiple times on fast tapping
    private bool _categorySelectorAppeared = false;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        SetContentView(Resource.Layout.activity_transaction_edit);

        var toolbar = FindViewById<AndroidX.AppCompat.Widget.Toolbar>(
            Resource.Id.transactionToolbar
        );
        SetSupportActionBar(toolbar);

        // handling Back Button
        var drawable = ContextCompat.GetDrawable(this, Resource.Drawable.abc_ic_ab_back_material);
        toolbar.NavigationIcon = drawable;
        drawable.SetColorFilter(Color.White, PorterDuff.Mode.SrcIn);
        toolbar.NavigationClick += (s, e) => OnBackPressed();

        // enhancing Category input behaviour with adding a list picker which is opened on extra click.
        // custom values can be also entered with standard keyboard
        var categoryInput = FindViewById<TextInputEditText>(Resource.Id.transactionEditCategory);
        categoryInput.Click += (s, e) =>
        {
            if (_categorySelectorAppeared)
                return;

            _categorySelectorAppeared = true;

            var items = ViewModel.Categories.ToArray();
            int selected = Array.IndexOf(items, ViewModel.Transaction.Category);

            var dialog = new AlertDialog.Builder(this);
            dialog.SetOnDismissListener(
                new DialogInterfaceOnDismissForCategoryPickerListener(() =>
                {
                    _categorySelectorAppeared = false;
                })
            );
            dialog
                .SetTitle("Select Category")
                .SetSingleChoiceItems(
                    items,
                    selected,
                    (dialog, args) =>
                    {
                        ViewModel.Transaction.Category = items[args.Which];
                        ((AlertDialog)dialog).Dismiss();
                    }
                )
                .Show();
        };

        // date input enhancement with date+time pickers
        var dateInput = FindViewById<TextInputEditText>(Resource.Id.transactionEditDate);
        dateInput.Click += (s, e) =>
        {
            var date = ViewModel.Transaction?.Date ?? DateTime.Now;

            new DatePickerDialog(
                this,
                (s, dateArgs) =>
                {
                    var selectedDate = dateArgs.Date;

                    new TimePickerDialog(
                        this,
                        (ts, timeArgs) =>
                        {
                            var dateTime = new DateTime(
                                selectedDate.Year,
                                selectedDate.Month,
                                selectedDate.Day,
                                timeArgs.HourOfDay,
                                timeArgs.Minute,
                                0
                            );

                            ViewModel.Transaction.Date = dateTime;
                        },
                        date.Hour,
                        date.Minute,
                        true
                    ).Show();
                },
                date.Year,
                date.Month - 1,
                date.Day
            ).Show();
        };
    }

    private class DialogInterfaceOnDismissForCategoryPickerListener
        : Java.Lang.Object,
            IDialogInterfaceOnDismissListener
    {
        private readonly Action _onDismiss;

        public DialogInterfaceOnDismissForCategoryPickerListener(Action onDismiss) =>
            _onDismiss = onDismiss;

        public void OnDismiss(IDialogInterface dialog) => _onDismiss();
    }
}
