using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using WalletVexo.Fluent.Extensions;
using WalletVexo.Services;
using WalletVexo.Tor.StatusChecker;

namespace WalletVexo.Fluent.Models.UI;

public partial class TorStatusCheckerModel
{
	public TorStatusCheckerModel(IServices services)
	{
		Issues = services.EventBus
			.AsObservable<TorNetworkStatusChanged>()
			.Select(e => e.ReportedIssues.ToList());
	}

	public IObservable<IList<Issue>> Issues { get; }
}
