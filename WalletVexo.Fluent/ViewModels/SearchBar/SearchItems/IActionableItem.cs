using System.Threading.Tasks;

namespace WalletVexo.Fluent.ViewModels.SearchBar.SearchItems;

public interface IActionableItem : ISearchItem
{
	Func<Task> Activate { get; }
}
