using Realms;

namespace ExpenseTracker.Core.Models;

[MapTo("Transactions")]
// ReSharper disable once RedundantExtendsListEntry
internal partial class TransactionModel : IRealmObject
{
    [PrimaryKey]
    public Guid Id { get; set; }

    public DateTimeOffset Date { get; set; }

    public decimal Amount { get; set; }

    // ReSharper disable once InconsistentNaming
    // ReSharper disable once MemberCanBePrivate.Global
    public int _Type { get; set; }

    [Ignored]
    public TransactionType Type
    {
        get => (TransactionType)_Type;
        set => _Type = (int)value;
    }

    public string? Category { get; set; }
}
