using WalletVexo.Blockchain.Keys;
using WalletVexo.Blockchain.TransactionProcessing;

namespace WalletVexo.Tests.Helpers;

public static class TransactionProcessorExtensions
{
	public static HdPubKey NewKey(this TransactionProcessor me, string label)
	{
		return me.KeyManager.GenerateNewKey(label, KeyState.Clean, isInternal: true);
	}
}
