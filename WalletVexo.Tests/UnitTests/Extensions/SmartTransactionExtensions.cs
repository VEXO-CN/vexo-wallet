using WalletVexo.Blockchain.Transactions;

namespace WalletVexo.Tests.UnitTests.Extensions;

public static class SmartTransactionExtensions
{
	public static bool IsRBF(this SmartTransaction tx) => !tx.Confirmed;
}
