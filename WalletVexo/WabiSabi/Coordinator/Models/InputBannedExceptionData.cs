namespace WalletVexo.WabiSabi.Coordinator.Models;

public record InputBannedExceptionData(DateTimeOffset BannedUntil) : ExceptionData;
