namespace Wallet.Api.Application;

public enum WalletError { InsufficientFunds, IdempotencyConflict, TransactionCancelled, NotCancellable, RoundCancelled }
