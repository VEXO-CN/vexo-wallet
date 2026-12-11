using System.Windows.Input;
using WalletVexo.Fluent.ViewModels.Navigation;

namespace WalletVexo.Fluent.ViewModels;

public abstract class TriggerCommandViewModel(UiContext uiContext) : RoutableViewModel(uiContext)
{
	public abstract ICommand TargetCommand { get; }
}
