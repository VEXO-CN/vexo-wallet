using System.Threading;
using System.Threading.Tasks;
using WalletVexo.Blockchain.BlockFilters;
using WalletVexo.Storages;

namespace WalletVexo.Tests.UnitTests.Mocks;

class TestableFilterManager : IFilterManager
{
	public required Func<uint, int, CancellationToken, Task<FilterModel[]>> OnFetchBatchAsync { get; init; }
	public Task<FilterModel[]> FetchBatchAsync(uint fromHeight, int batchSize, CancellationToken cancellationToken) =>
		OnFetchBatchAsync.Invoke(fromHeight, batchSize, cancellationToken);
}
