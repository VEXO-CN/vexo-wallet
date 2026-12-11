using WalletVexo.WabiSabi.Coordinator.Rounds;

namespace WalletVexo.WabiSabi.Coordinator.Models;

public record WrongPhaseExceptionData(Phase CurrentPhase) : ExceptionData;
