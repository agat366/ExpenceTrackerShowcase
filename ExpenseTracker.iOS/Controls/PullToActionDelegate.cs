namespace ExpenseTracker.iOS.Controls;

public class PullToActionDelegate : UITableViewDelegate
{
    public PullToActionDelegate() { }

    public event EventHandler OnWillEndDragging;
    public event EventHandler OnScrolled;

    public override void Scrolled(UIScrollView scrollView)
    {
        OnScrolled?.Invoke(scrollView, EventArgs.Empty);
    }

    public override void WillEndDragging(
        UIScrollView scrollView,
        CGPoint velocity,
        ref CGPoint targetContentOffset
    )
    {
        OnWillEndDragging?.Invoke(scrollView, EventArgs.Empty);
    }
}
