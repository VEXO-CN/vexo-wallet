using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace WalletVexo.Fluent.Views.Dialogs;

public class CreatePasswordDialogView : UserControl
{
	public CreatePasswordDialogView()
	{
		InitializeComponent();
	}

	private void InitializeComponent()
	{
		AvaloniaXamlLoader.Load(this);
	}
}
