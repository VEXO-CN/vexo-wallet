using WalletVexo.Fluent.Models.Wallets;
using WalletVexo.Fluent.ViewModels.Wallets;

namespace WalletVexo.Fluent.ViewModels.Navigation;

public interface IWalletNavigation
{
	IWalletViewModel? To(IWalletModel wallet);
}

public interface IWalletSelector : IWalletNavigation
{
	IWalletViewModel? SelectedWallet { get; }

	IWalletModel? SelectedWalletModel { get; }
}
