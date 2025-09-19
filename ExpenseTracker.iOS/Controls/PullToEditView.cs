using ObjCRuntime;

namespace ExpenseTracker.iOS.Controls;

/// <summary>
/// Implements behaviour similar to RefreshControl, but with extra ability not to trigger refreshing (action) until pulled by user.
/// Should be improved to have flexible titles to get used not only for Editing action triggering.
/// </summary>
public class PullToEditView : UIView
{
    const int PullTriggerInsetHeight = 100;
    readonly PullToActionDelegate _scrollViewDelegate;

    UILabel _label;

    private int _currentScrollPosition = 0;
    private bool _isEnabled;

    public CGPoint ContentInitialOffset { get; set; }

    /// <summary>
    /// When not enabled, not visible and not responding to any user interactions.
    /// </summary>
    public bool IsEnabled
    {
        get => _isEnabled;
        set
        {
            _isEnabled = value;
            SetupAppearance();
        }
    }

    public event EventHandler OnTriggered;

    public PullToEditView() { }

    protected internal PullToEditView(NativeHandle handle)
        : base(handle) { }

    public PullToEditView(CGRect cgRect, PullToActionDelegate scrollViewDelegate)
        : base(cgRect)
    {
        _scrollViewDelegate = scrollViewDelegate;

        _scrollViewDelegate.OnScrolled += (sender, _) =>
        {
            var scrollView = (UIScrollView)sender;
            var pullDistance = ContentInitialOffset.Y - scrollView.ContentOffset.Y;

            _currentScrollPosition = (int)pullDistance;

            SetupAppearance();
        };

        _scrollViewDelegate.OnWillEndDragging += (sender, _) =>
        {
            if (!IsEnabled)
                return;

            if (_currentScrollPosition > PullTriggerInsetHeight)
                OnTriggered?.Invoke(this, EventArgs.Empty);
        };

        Initialize();
    }

    private void SetupAppearance()
    {
        Hidden = !IsEnabled;

        _label.Text =
            IsEnabled && _currentScrollPosition > 0
                ? _currentScrollPosition > PullTriggerInsetHeight
                    ? "Release to Edit"
                    : "Pull to Edit"
                : "";
        _label.TextColor =
            IsEnabled && _currentScrollPosition > PullTriggerInsetHeight
                ? UIColor.Orange
                : UIColor.Label;
        _label.Alpha =
            _currentScrollPosition > 0
                ? Math.Min(1f, (float)_currentScrollPosition / PullTriggerInsetHeight)
                : 0;
        _label.Transform = CGAffineTransform.MakeTranslation(
            0,
            -(float)_currentScrollPosition / 1.5f
        );
    }

    private void Initialize()
    {
        _label = new UILabel(Bounds)
        {
            Text = "Pull to Edit",
            TextAlignment = UITextAlignment.Center,
            AutoresizingMask = UIViewAutoresizing.FlexibleWidth | UIViewAutoresizing.FlexibleHeight,
        };
        AddSubview(_label);
    }
}
