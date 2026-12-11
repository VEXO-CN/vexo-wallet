using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace WalletVexo.Fluent.Views.Wallets.Settings;

public class ResyncWalletView : UserControl
{
	public ResyncWalletView()
	{
		InitializeComponent();
	}

	private void InitializeComponent()
	{
		AvaloniaXamlLoader.Load(this);
	}
}
