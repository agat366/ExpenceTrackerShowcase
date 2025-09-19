using ExpenseTracker.Core.Services;

namespace ExpenseTracker.iOS.Services;

public class IosUserInteractionService : IUserInteractionService
{
    UIViewController GetTopViewController()
    {
        var window = UIApplication.SharedApplication.KeyWindow;
        if (window?.RootViewController == null)
            throw new InvalidOperationException("No root view controller available");

        var vc = window.RootViewController;
        while (vc.PresentedViewController != null)
            vc = vc.PresentedViewController;
        return vc;
    }

    public Task ShowAlert(string title, string message, string okButton = "OK")
    {
        var tcs = new TaskCompletionSource<bool>();
        var alert = UIAlertController.Create(title, message, UIAlertControllerStyle.Alert);
        alert.AddAction(
            UIAlertAction.Create(okButton, UIAlertActionStyle.Default, _ => tcs.TrySetResult(true))
        );
        GetTopViewController().PresentViewController(alert, true, null);
        return tcs.Task;
    }

    public Task<bool> ShowConfirm(
        string title,
        string message,
        string okButton,
        string cancelButton,
        bool okIsDanger = false
    )
    {
        var tcs = new TaskCompletionSource<bool>();
        var alert = UIAlertController.Create(title, message, UIAlertControllerStyle.Alert);
        alert.AddAction(
            UIAlertAction.Create(
                cancelButton,
                UIAlertActionStyle.Cancel,
                _ => tcs.TrySetResult(false)
            )
        );
        alert.AddAction(
            UIAlertAction.Create(
                okButton,
                okIsDanger ? UIAlertActionStyle.Destructive : UIAlertActionStyle.Default,
                _ => tcs.TrySetResult(true)
            )
        );
        GetTopViewController().PresentViewController(alert, true, null);
        return tcs.Task;
    }

    public Task<int> ShowActionSheet(
        string title,
        string cancel,
        string[] options,
        bool lastItemIsDanger = false
    )
    {
        var tcs = new TaskCompletionSource<int>();
        var alert = UIAlertController.Create(title, null, UIAlertControllerStyle.ActionSheet);

        for (var index = 0; index < options.Length; index++)
        {
            var option = options[index];
            var itemType =
                lastItemIsDanger && index == options.Length - 1
                    ? UIAlertActionStyle.Destructive
                    : UIAlertActionStyle.Default;
            var localIndex = index;
            alert.AddAction(
                UIAlertAction.Create(option, itemType, _ => tcs.TrySetResult(localIndex))
            );
        }

        if (!string.IsNullOrWhiteSpace(cancel))
            alert.AddAction(
                UIAlertAction.Create(cancel, UIAlertActionStyle.Cancel, _ => tcs.TrySetResult(-1))
            );

        GetTopViewController().PresentViewController(alert, true, null);

        return tcs.Task;
    }
}
