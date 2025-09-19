using ObjCRuntime;

namespace ExpenseTracker.iOS.Controls;

/// <summary>
/// A picker for selection of string values. Can switch to standard keyboard and back.
/// </summary>
public class ListPickerView : UIPickerView
{
    private ListPickerViewModel _model;

    public event EventHandler<string> OnItemSelected;

    public IEnumerable<string> Items
    {
        get => _model.Items;
        set => _model.Items = value.ToArray();
    }

    public ListPickerView()
    {
        Initialize();
    }

    public ListPickerView(NSCoder coder)
        : base(coder)
    {
        Initialize();
    }

    protected ListPickerView(NSObjectFlag t)
        : base(t)
    {
        Initialize();
    }

    protected internal ListPickerView(NativeHandle handle)
        : base(handle)
    {
        Initialize();
    }

    public ListPickerView(CGRect frame)
        : base(frame)
    {
        Initialize();
    }

    private void Initialize()
    {
        _model = new ListPickerViewModel(value => OnItemSelected?.Invoke(this, value));
        Model = _model;
    }

    private bool _isNaturalKeyboardMode = false;

    public void AttachTo(UITextField input)
    {
        var toolbarCategorySwitch = new UIToolbar();
        toolbarCategorySwitch.SizeToFit();
        var switchButton = new UIBarButtonItem(
            "Switch",
            UIBarButtonItemStyle.Plain,
            (s, e) =>
            {
                input.ResignFirstResponder();
                if (!_isNaturalKeyboardMode)
                {
                    // switching to standard keyboard
                    input.InputView = null;
                }
                else
                {
                    // back to this picker
                    input.InputView = this;
                }
                input.ReloadInputViews();
                input.BecomeFirstResponder();

                _isNaturalKeyboardMode = !_isNaturalKeyboardMode;
            }
        );
        toolbarCategorySwitch.SetItems([switchButton], false);

        input.InputView = this;
        input.KeyboardType = UIKeyboardType.Default;
        input.InputAccessoryView = toolbarCategorySwitch;
    }
}

public class ListPickerViewModel : UIPickerViewModel
{
    public string[] Items { get; set; } = [];
    private readonly Action<string> _onSelected;

    public ListPickerViewModel(Action<string> onSelected)
    {
        _onSelected = onSelected;
    }

    public override nint GetComponentCount(UIPickerView picker) => 1;

    public override nint GetRowsInComponent(UIPickerView picker, nint component) => Items.Length;

    public override string GetTitle(UIPickerView picker, nint row, nint component) => Items[row];

    public override void Selected(UIPickerView picker, nint row, nint component)
    {
        _onSelected?.Invoke(Items[row]);
    }
}
