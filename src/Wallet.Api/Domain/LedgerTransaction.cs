namespace Wallet.Api.Domain;

public class LedgerTransaction
{
    public required string Id { get; set; } //idempotency key
    public required string PlayerId { get; set; }
    public TransactionType Type { get; set; }
    public long AmountCents { get; set; } // amount is in cents
    public long BalanceAfterCents { get; set; }
    public Guid? RoundId { get; set; } // this one ties the current bet with the specific transaction for auditing, it can also be used for reversing a transaction
    public string? ReferenceTransactionId { get; set; } // this one is set only on cancel rows, it is tied to the original transaction that was canceled
    public DateTimeOffset CreatedAt { get; set; } // timestamp
}
