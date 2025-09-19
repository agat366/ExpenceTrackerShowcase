using Android.Content;
using ExpenseTracker.Core.Services;
using MvvmCross;
using MvvmCross.Platforms.Android;

namespace ExpenseTracker.Droid.Services;

public class AndroidUserInteractionsService : IUserInteractionService
{
    public Context? CurrentActivity =>
        Mvx.IoCProvider.Resolve<IMvxAndroidCurrentTopActivity>().Activity;

    public Task ShowAlert(string title, string message, string okButton = "OK")
    {
        var tcs = new TaskCompletionSource<bool>();

        var activity = CurrentActivity;
        if (activity == null)
        {
            tcs.SetException(new InvalidOperationException("No current activity available"));
            return tcs.Task;
        }

        var builder = new AlertDialog.Builder(activity);
        builder.SetTitle(title);
        builder.SetMessage(message);
        builder.SetPositiveButton(okButton, (sender, args) => tcs.TrySetResult(true));
        builder.SetCancelable(false);
        builder.Show();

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

        var activity = CurrentActivity;
        if (activity == null)
        {
            tcs.SetException(new InvalidOperationException("No current activity available"));
            return tcs.Task;
        }

        var builder = new AlertDialog.Builder(activity);
        builder.SetTitle(title);
        builder.SetMessage(message);
        builder.SetPositiveButton(okButton, (sender, args) => tcs.SetResult(true));
        builder.SetNegativeButton(cancelButton, (sender, args) => tcs.SetResult(false));
        builder.SetCancelable(false);
        var dialog = builder.Show();

        if (okIsDanger && dialog.GetButton((int)DialogButtonType.Positive) is Button positiveButton)
        {
            positiveButton.SetTextColor(Android.Graphics.Color.Red);
        }

        return tcs.Task;
    }

    /// <summary>
    /// Not implemented for Android.
    /// </summary>
    /// <param name="title"></param>
    /// <param name="cancel"></param>
    /// <param name="options"></param>
    /// <param name="lastItemIsDanger"></param>
    /// <returns></returns>
    public Task<int> ShowActionSheet(
        string title,
        string cancel,
        string[] options,
        bool lastItemIsDanger = false
    )
    {
        throw new NotImplementedException("Action sheet not implemented for Android.");
    }
}
