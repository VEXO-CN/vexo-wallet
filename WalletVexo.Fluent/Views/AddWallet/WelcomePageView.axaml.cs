using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace WalletVexo.Fluent.Views.AddWallet;

public class WelcomePageView : UserControl
{
	public WelcomePageView()
	{
		InitializeComponent();
	}

	private void InitializeComponent()
	{
		AvaloniaXamlLoader.Load(this);
	}
}
