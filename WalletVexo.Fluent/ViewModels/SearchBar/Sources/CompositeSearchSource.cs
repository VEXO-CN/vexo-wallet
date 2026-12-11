using System.Linq;
using System.Reactive.Linq;
using DynamicData;
using WalletVexo.Fluent.ViewModels.SearchBar.Patterns;
using WalletVexo.Fluent.ViewModels.SearchBar.SearchItems;

namespace WalletVexo.Fluent.ViewModels.SearchBar.Sources;

public class CompositeSearchSource : ISearchSource
{
	private readonly ISearchSource[] _sources;

	public CompositeSearchSource(params ISearchSource[] sources)
	{
		_sources = sources;
	}

	public IObservable<IChangeSet<ISearchItem, ComposedKey>> Changes => _sources.Select(r => r.Changes).Merge();
}
