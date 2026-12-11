using NBitcoin;
using WalletVexo.Blockchain.TransactionBuilding;

namespace WalletVexo.Fluent.Models;

public class TransactionAuthorizationInfo(UnsignedTransactionResult unsignedTransactionResult)
{
	public UnsignedTransactionResult UnsignedResult { get; } = unsignedTransactionResult;
	public PSBT Psbt => UnsignedResult.Psbt;
	public SignedTransactionResult? SignedResult { get; set; }
}
