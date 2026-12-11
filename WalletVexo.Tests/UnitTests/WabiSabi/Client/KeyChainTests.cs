using NBitcoin;
using System.Linq;
using WalletVexo.Blockchain.Keys;
using WalletVexo.Tests.Helpers;
using WalletVexo.WabiSabi.Client;
using WalletVexo.Wallets;
using Xunit;

namespace WalletVexo.Tests.UnitTests.WabiSabi.Client;

public class KeyChainTests
{
	[Fact]
	public void SignTransactionTest()
	{
		var keyManager = KeyManager.CreateNew(out _, "", Network.Main);
		var destinationProvider = new InternalDestinationProvider(keyManager);
		var keyChain = new KeyChain(keyManager,"");

		var coinDestination = destinationProvider.GetNextDestinations(1, false).First();
		var coin = new Coin(BitcoinFactory.CreateOutPoint(), new TxOut(Money.Coins(1.0m), coinDestination));

		var transaction = Transaction.Create(Network.Main);
		transaction.Inputs.Add(coin.Outpoint);
		var psbt = PSBT.FromTransaction(transaction, Network.Main);
		psbt.Inputs[0].WitnessUtxo = coin.TxOut;

		keyChain.Sign(psbt);
		psbt.Finalize();

		var signedTx = psbt.ExtractTransaction();
		Assert.True(signedTx.HasWitness);
	}
}
