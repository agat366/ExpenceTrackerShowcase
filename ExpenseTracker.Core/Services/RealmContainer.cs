using ExpenseTracker.Core.Helpers;
using ExpenseTracker.Core.Models;
using JetBrains.Annotations;
using Realms;

namespace ExpenseTracker.Core.Services;

[UsedImplicitly]
internal sealed class RealmContainer : IRealmContainer
{
    private const string FileName = "expense_tracker.realm";

    private static readonly string[] PredefinedCategories =
    [
        "Salary",
        "Car",
        "Coffee",
        "Education",
        "Family",
    ];

    private Realm? _realm;

    public Realm Realm => _realm ?? OpenRealm();

    private Realm OpenRealm()
    {
        var configuration = new RealmConfiguration(FileName)
        {
            SchemaVersion = 1,
            ShouldDeleteIfMigrationNeeded = true
        };

        _realm = Realm.GetInstance(configuration);

        _realm.Write(() =>
        {
            if (_realm.All<TransactionModel>().Any())
            {
                return;
            }

            _realm.Add(
                new TransactionModel
                {
                    Id = Guid.NewGuid(),
                    Date = DateTimeOffset.UtcNow - TimeSpan.FromDays(1),
                    Amount = 150.50m,
                    Type = TransactionType.Expense,
                    Category = "Fuel"
                }
            );

            _realm.Add(
                new TransactionModel
                {
                    Id = Guid.NewGuid(),
                    Date = DateTimeOffset.UtcNow - TimeSpan.FromDays(2),
                    Amount = 2250m,
                    Type = TransactionType.Income,
                    Category = "Salary"
                }
            );
        });

        return _realm;
    }

    public IEnumerable<string> GetTransactionCategories()
    {
        return (
            Realm
                .All<TransactionModel>()
                .ToArray() // realm doesn't support select, distinct etc., so selecting all the bunch in the beginning
                .Select(x => x.Category)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Union(PredefinedCategories)
                .Select(StringHelper.FirstCharToUpper)
                .Distinct()
                .Order()
                .ToArray() ?? []
        )!;
    }
}
