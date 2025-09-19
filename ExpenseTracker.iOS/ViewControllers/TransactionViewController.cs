using System.Globalization;
using ExpenseTracker.Core.ViewModels;
using ExpenseTracker.iOS.Controls;
using ExpenseTracker.iOS.Converters;
using ExpenseTracker.iOS.Extensions;
using JetBrains.Annotations;
using MvvmCross.Platforms.Ios.Presenters.Attributes;
using MvvmCross.Platforms.Ios.Views;
using MvvmCross.Presenters;
using MvvmCross.Presenters.Attributes;
using MvvmCross.ViewModels;
using ObjCRuntime;

namespace ExpenseTracker.iOS.ViewControllers;

[Preserve(AllMembers = true)]
[MvxFromStoryboard("Main")]
[UsedImplicitly]
public partial class TransactionViewController
    : MvxTableViewController<TransactionViewModel>,
        IMvxOverridePresentationAttribute
{
    // on first presentation only (in view mode) the page indicates ability of having "Pull to edit"
    static bool _hadBeenDisplayedOncePerAppLifetime = false;
    const int PullToEditViewHeight = 20;

    UIDatePicker _editDatePicker;
    ListPickerView _editCategoryPickerView;
    UIBarButtonItem _saveButton;
    UIBarButtonItem _spinnerBusy;
    UIActivityIndicatorView _spinnerBusyCore;
    PullToEditView _pullView;
    PullToActionDelegate _pullToEditDelegate;

    public TransactionViewController(NativeHandle handle)
        : base(handle)
    {
        /* Required constructor */
    }

    public MvxBasePresentationAttribute PresentationAttribute(MvxViewModelRequest request)
    {
        var instanceRequest = request as MvxViewModelInstanceRequest;
        var viewModel = instanceRequest?.ViewModelInstance as TransactionViewModel;

        if (viewModel.IsNew)
        {
            return new MvxModalPresentationAttribute()
            {
                WrapInNavigationController = true,
                ModalTransitionStyle = UIModalTransitionStyle.CoverVertical,
                ModalPresentationStyle = UIModalPresentationStyle.PageSheet,
            };
        }
        return new MvxChildPresentationAttribute();
    }

    public override void ViewDidLoad()
    {
        base.ViewDidLoad();

        NavigationController!.NavigationBar.PrefersLargeTitles = true;

        InitializePresentation();

        SetupBindings();
    }

    public override async void ViewDidAppear(bool animated)
    {
        base.ViewDidAppear(animated);

        if (!ViewModel.IsEditing && !ViewModel.IsNew)
        {
            if (!_hadBeenDisplayedOncePerAppLifetime)
            {
                _hadBeenDisplayedOncePerAppLifetime = true;
                IndicateEditingOptionAvailable();
            }
        }

        _pullView.ContentInitialOffset = TableView.ContentOffset;
    }

    private void IndicateEditingOptionAvailable()
    {
        var tv = TableView;
        var initialOffset = tv.ContentOffset;
        UIView.Animate(
            0.4,
            0,
            UIViewAnimationOptions.CurveEaseInOut,
            () =>
            {
                tv.SetContentOffset(new CGPoint(initialOffset.X, initialOffset.Y - 40), true);
            },
            async () =>
            {
                await Task.Delay(850);

                UIView.Animate(
                    0.4,
                    0,
                    UIViewAnimationOptions.CurveEaseInOut,
                    () =>
                    {
                        tv.SetContentOffset(initialOffset, true);
                    },
                    null
                );
            }
        );
    }

    private void SetupBindings()
    {
        // !!! these required to UITextField handle binding well
        // otherwise MvvmCross throws strange exceptions.
        // potentially that can be caused by materialization of the cells from the storyboard outlets. Not quite sure the cause of the issue.
        _editAmountTableViewCell.Input.EditingChanged += (sender, e) => { };
        _editAmountTableViewCell.Input.EditingDidEnd += (sender, e) => { };
        _editCategoryTableViewCell.Input.EditingChanged += (sender, e) => { };
        _editCategoryTableViewCell.Input.EditingDidEnd += (sender, e) => { };
        _editDateTableViewCell.Input.EditingChanged += (sender, e) => { };
        _editDateTableViewCell.Input.EditingDidEnd += (sender, e) => { };

        // utilizing the converter to display it accordingly to the rest of UI
        _editAmountTableViewCell.Input.Placeholder = new AmountToCurrencyValueConverter()
            .Convert(0m, null, null, CultureInfo.CurrentCulture)
            ?.ToString();

        var set = CreateBindingSet();

        // categories picker
        set.Bind(_editCategoryPickerView).For(p => p.Items).To(vm => vm.Categories);

        // transaction type
        set.Bind(_editTransactionType).To(vm => vm.Transaction.Type);

        // amount
        set.Bind(_editAmountTableViewCell.Input)
            .To(vm => vm.Transaction.Amount)
            .WithConversion<DecimalForInputValueConverter>()
            .For("TextOnEdited"); // input custom behavior
        set.Bind(_editAmountTableViewCell.Info)
            .To(vm => vm.Transaction.Amount)
            .WithConversion<AmountToCurrencyValueConverter>();
        // amount color based on transaction type
        set.Bind(_editAmountTableViewCell.Input)
            .For(v => v.TextColor)
            .To(vm => vm.Transaction.Type)
            .WithConversion<TransactionTypeToColorValueConverter>();
        set.Bind(_editAmountTableViewCell.Info)
            .For(v => v.TextColor)
            .To(vm => vm.Transaction.Type)
            .WithConversion<TransactionTypeToColorValueConverter>();

        // category
        set.Bind(_editCategoryTableViewCell.Input).To(vm => vm.Transaction.Category);
        set.Bind(_editCategoryTableViewCell.Info).To(vm => vm.Transaction.Category);

        // date
        set.Bind(_editDateTableViewCell.Input)
            .To(vm => vm.Transaction.Date)
            .WithConversion<DateTimeToStringValueConverter>();
        set.Bind(_editDateTableViewCell.Info)
            .To(vm => vm.Transaction.Date)
            .WithConversion<DateTimeToStringValueConverter>();
        set.Bind(_editDatePicker).To(vm => vm.Transaction.Date);

        //extras
        set.Bind(_pullView)
            .For(c => c.IsEnabled)
            .To(
                $"And(!{nameof(TransactionViewModel.IsEditing)}, !{nameof(TransactionViewModel.IsNew)})"
            );
        set.Bind(this).For(c => c.IsBusy).To(vm => vm.IsBusy);
        set.Bind(this).For(c => c.IsEditing).To(vm => vm.IsEditing);

        set.Bind(_saveButton).To(vm => vm.SaveCommand);

        set.Apply();

        // setting initial value for the segmented control
        _editTransactionType.SelectedSegment = (int)(ViewModel.Transaction?.Type ?? 0);
    }

    #region Proxy Bindings for UI extra logic

    /// <summary>
    /// Write-only proxy property for binding ViewModel.IsBusy to UI state.
    /// The getter is not used in one-way bindings and throws by design.
    /// </summary>
    public bool IsBusy
    {
        get =>
            throw new NotImplementedException("IsBusy getter is not used in this implementation");
        set => SetRightBarItem();
    }

    private bool? _isEditing;
    public bool IsEditing
    {
        get => _isEditing ?? false; // not used
        set
        {
            var isActualChange = _isEditing != null && _isEditing != value;
            _isEditing = value;
            SetRightBarItem();
#pragma warning disable CS4014 // awaiting not important in current context
            SetDataColumnsEditingState(isActualChange);
#pragma warning restore CS4014 //awaiting not important in current context
        }
    }

    #endregion

    private void InitializePresentation()
    {
        // hides keyboard when tapped outside any control
        var tap = new UITapGestureRecognizer(() =>
        {
            View.EndEditing(true);
        });
        tap.CancelsTouchesInView = false;
        View.AddGestureRecognizer(tap);

        InitializeRightBarCommands();
        InitializePullToEditPresentation();

        InitializeMainControlsPresentation();
    }

    private void InitializeRightBarCommands()
    {
        _saveButton = new UIBarButtonItem("Save", UIBarButtonItemStyle.Plain, null);

        _spinnerBusyCore = new UIActivityIndicatorView(UIActivityIndicatorViewStyle.Medium);
        _spinnerBusyCore.StartAnimating();
        _spinnerBusy = new UIBarButtonItem(_spinnerBusyCore);
    }

    private void InitializePullToEditPresentation()
    {
        _pullToEditDelegate = new PullToActionDelegate();
        TableView.Delegate = _pullToEditDelegate;

        _pullView = new PullToEditView(
            new CGRect(0, -PullToEditViewHeight, TableView.Bounds.Width, PullToEditViewHeight),
            _pullToEditDelegate
        );
        _pullView.OnTriggered += (sender, args) =>
        {
            ViewModel.RequestEditingCommand.Execute(null);
        };

        // Insert pullView above any other content (although, there seems no any other)
        if (View.Subviews.Any())
            View.InsertSubviewAbove(_pullView, View.Subviews.First());
        else
            View.AddSubview(_pullView);

        View.BringSubviewToFront(_pullView);
    }

    private void InitializeMainControlsPresentation()
    {
        // transaction type control
        if (ViewModel.IsNew)
        {
            _editTransactionTypeView.Hidden = false; // initially hidden before binding
            _editTransactionTypeView.Frame = new CGRect(
                0,
                0,
                TableView.Frame.Width,
                _editTransactionTypeView.Frame.Height
            );
            // placing Transaction Type selector to the header not to interfere with basic data fields
            TableView.TableHeaderView = _editTransactionTypeView;
        }

        // amount control
        _editAmountTableViewCell.Input.KeyboardType = UIKeyboardType.DecimalPad;

        // date control
        _editDatePicker = new UIDatePicker
        {
            Mode = UIDatePickerMode.DateAndTime,
            TimeZone = NSTimeZone.LocalTimeZone,
            PreferredDatePickerStyle = UIDatePickerStyle.Wheels, // or Compact for iOS 14+
        };
        _editDateTableViewCell.Input.InputView = _editDatePicker; // Add toolbar with Done button
        var toolbar = new UIToolbar(new CGRect(0, 0, UIScreen.MainScreen.Bounds.Width, 44));
        var doneButton = new UIBarButtonItem(
            UIBarButtonSystemItem.Done,
            (s, e) =>
            {
                var selectedDate = _editDatePicker.Date;
                ViewModel.Transaction.Date = selectedDate.ToDateTime();
                _editDateTableViewCell.Input.ResignFirstResponder();
            }
        );
        toolbar.Items = [new UIBarButtonItem(UIBarButtonSystemItem.FlexibleSpace), doneButton];
        _editDateTableViewCell.Input.InputAccessoryView = toolbar;
        // disabling manual editing
        _editDateTableViewCell.Input.ShouldChangeCharacters = (_, _, _) => false;

        // category control
        _editCategoryPickerView = new ListPickerView();
        _editCategoryPickerView.OnItemSelected += (sender, value) =>
        {
            ViewModel.Transaction.Category = value;
            _editCategoryTableViewCell.Input.ResignFirstResponder();
        };
        _editCategoryPickerView.AttachTo(_editCategoryTableViewCell.Input);
    }

    private void SetRightBarItem()
    {
        if (ViewModel.IsBusy)
            NavigationItem.RightBarButtonItem = _spinnerBusy;
        else if (ViewModel.IsEditing)
            NavigationItem.RightBarButtonItem = _saveButton;
        else
            NavigationItem.RightBarButtonItem = null;

        if (ViewModel.IsBusy)
            _spinnerBusyCore.StartAnimating();
        else
            _spinnerBusyCore.StopAnimating();
    }

    /// <summary>
    /// Switching editable cells from view to edit gradually to have nice general animation effect.
    /// </summary>
    /// <param name="animated"></param>
    private async Task SetDataColumnsEditingState(bool animated)
    {
        if (!animated)
            await Task.Delay(150); // a bit of delay while the scrolling gets back to top

        var dataColumns = new[]
        {
            _editAmountTableViewCell,
            _editCategoryTableViewCell,
            _editDateTableViewCell,
        };
        foreach (var column in dataColumns)
        {
#pragma warning disable CS4014
            // need to launch all the animations independently on the time each of the control animation duration
            column.SetIsEditing(ViewModel.IsEditing, animated);
#pragma warning restore CS4014
            if (animated)
                await Task.Delay(175);
        }

        if (ViewModel.IsEditing)
        {
            // focusing the first input on the page and selecting the value
            _editAmountTableViewCell.Input.BecomeFirstResponder();
            _editAmountTableViewCell.Input.SelectedTextRange =
                _editAmountTableViewCell.Input.GetTextRange(
                    _editAmountTableViewCell.Input.BeginningOfDocument,
                    _editAmountTableViewCell.Input.EndOfDocument
                );
        }
    }
}
