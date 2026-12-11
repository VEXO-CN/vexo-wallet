using WalletVexo.Blockchain.TransactionBuilding;

namespace WalletVexo.Fluent.Models.Wallets;

public record CancellingTransaction(
	RegularTransactionModel TargetTransaction,
	SignedTransactionResult CancelTransaction,
	Amount Fee);
