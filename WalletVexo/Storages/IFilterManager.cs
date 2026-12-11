using WalletVexo.Blockchain.BlockFilters;

namespace WalletVexo.Storages;

public interface IFilterManager
{
	Task<FilterModel[]> FetchBatchAsync(uint fromHeight, int batchSize, CancellationToken cancellationToken);
}
