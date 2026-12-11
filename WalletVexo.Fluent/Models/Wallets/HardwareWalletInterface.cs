using System.Threading;
using System.Threading.Tasks;
using WalletVexo.Helpers;
using WalletVexo.Hwi.Models;

namespace WalletVexo.Fluent.Models.Wallets;

public class HardwareWalletInterface
{
	private readonly IServices _services;

	public HardwareWalletInterface(IServices services)
	{
		_services = services;
	}

	public Task<HwiEnumerateEntry[]> DetectAsync(CancellationToken cancelToken)
	{
		return HardwareWalletOperationHelpers.DetectAsync(_services.GetNetwork(), cancelToken);
	}

	public Task InitHardwareWalletAsync(HwiEnumerateEntry device, CancellationToken cancelToken)
	{
		return HardwareWalletOperationHelpers.InitHardwareWalletAsync(device, _services.GetNetwork(), cancelToken);
	}
}
