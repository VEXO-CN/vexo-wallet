using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace WalletVexo.Fluent.Views.Wallets.Transactions.Outputs;

public class OutputsCoinListView : UserControl
{
	public OutputsCoinListView()
	{
		InitializeComponent();
	}

	private void InitializeComponent()
	{
		AvaloniaXamlLoader.Load(this);
	}
}
