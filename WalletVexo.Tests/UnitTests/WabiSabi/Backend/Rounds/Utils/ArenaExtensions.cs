using System.Linq;
using System.Collections.Generic;
using WalletVexo.WabiSabi.Coordinator.Rounds;
using WalletVexo.Coordinator.WabiSabi;

namespace WalletVexo.Tests.UnitTests.WabiSabi.Backend.Rounds.Utils;

public static class ArenaExtensions
{
	public static IEnumerable<Round> GetActiveRounds(this Arena arena)
		=> arena.Rounds.Where(x => x.Phase != Phase.Ended);
}
