using WalletVexo.WabiSabi.Coordinator.Models;

namespace WalletVexo.WabiSabi.Models;

public record Error(
	string Type,
	string ErrorCode,
	string Description,
	ExceptionData ExceptionData
);
