namespace ExpenseTracker.Core.Services;

public interface IUserInteractionService
{
    Task ShowAlert(string title, string message, string okButton = "OK");
    Task<bool> ShowConfirm(
        string title,
        string message,
        string okButton,
        string cancelButton,
        bool okIsDanger = false
    );
    Task<int> ShowActionSheet(
        string title,
        string cancel,
        string[] options,
        bool lastItemIsDanger = false
    );
}
