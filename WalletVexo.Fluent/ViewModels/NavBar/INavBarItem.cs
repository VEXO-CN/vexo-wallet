#pragma warning disable IDE0130 // Namespace does not match folder structure (see https://github.com/WalletVexo/WalletVexo/pull/10576#issuecomment-1552750543)

using System.ComponentModel;

namespace WalletVexo.Fluent;

public interface INavBarItem : INotifyPropertyChanged
{
	string Title { get; }
	string? IconName { get; }
	string? IconNameFocused { get; }
}
