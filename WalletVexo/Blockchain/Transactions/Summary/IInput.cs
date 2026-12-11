using NBitcoin;

namespace WalletVexo.Blockchain.Transactions.Summary;

public interface IInput
{
	Money? Amount { get; }
}
