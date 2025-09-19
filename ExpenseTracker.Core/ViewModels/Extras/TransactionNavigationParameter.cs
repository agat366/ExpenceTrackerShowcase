namespace ExpenseTracker.Core.ViewModels.Extras;

public sealed record TransactionNavigationParameter(Guid? Id = null, bool IsEditing = false);
