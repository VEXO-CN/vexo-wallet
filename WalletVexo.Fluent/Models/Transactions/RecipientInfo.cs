using NBitcoin;
using WalletVexo.Blockchain.Analysis.Clustering;
using WalletVexo.Blockchain.TransactionBuilding;

namespace WalletVexo.Fluent.Models.Transactions;

public record RecipientInfo(
	Destination Destination,
	Money Amount,
	LabelsArray Label,
	bool IsSubtractFee = false);
