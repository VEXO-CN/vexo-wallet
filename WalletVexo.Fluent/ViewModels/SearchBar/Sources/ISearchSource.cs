using DynamicData;
using WalletVexo.Fluent.ViewModels.SearchBar.Patterns;
using WalletVexo.Fluent.ViewModels.SearchBar.SearchItems;

namespace WalletVexo.Fluent.ViewModels.SearchBar.Sources;

public interface ISearchSource
{
	IObservable<IChangeSet<ISearchItem, ComposedKey>> Changes { get; }
}
