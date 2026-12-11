using ReactiveUI;
using WalletVexo.Fluent.Extensions;
using WalletVexo.Fluent.Helpers;
using WalletVexo.Fluent.Models.UI;
using WalletVexo.Fluent.Models.Wallets;
using WalletVexo.Logging;
using WalletVexo.Wallets;

namespace WalletVexo.Fluent.ViewModels.Wallets;

public class HardwareWalletViewModel : WalletViewModel
{
	internal HardwareWalletViewModel(UiContext uiContext, IWalletModel walletModel, Wallet wallet) : base(uiContext, walletModel, wallet)
	{
		BroadcastPsbtCommand = ReactiveCommand.CreateFromTask(async () =>
		{
			try
			{
				var file = await FileDialogHelper.OpenFileAsync("Import Transaction", new[] { "psbt", "txn", "*" });
				if (file is { })
				{
					var path = file.Path.LocalPath;
					var txn = await walletModel.Transactions.LoadFromFileAsync(path);
					Navigate().To().BroadcastTransaction(txn);
				}
			}
			catch (Exception ex)
			{
				Logger.LogError(ex);
				await ShowErrorAsync(Title, ex.ToUserFriendlyString(), "It was not possible to load the transaction.");
			}
		});
	}
}
