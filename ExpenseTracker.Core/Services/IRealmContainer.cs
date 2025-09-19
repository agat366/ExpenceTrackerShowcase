using Realms;

namespace ExpenseTracker.Core.Services;

public interface IRealmContainer
{
    Realm Realm { get; }
    IEnumerable<string> GetTransactionCategories();
}
