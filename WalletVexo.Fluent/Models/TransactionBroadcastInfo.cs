using WalletVexo.Fluent.Models.Wallets;

namespace WalletVexo.Fluent.Models;

public record TransactionBroadcastInfo(string TransactionId, int InputCount, int OutputCount, Amount? InputAmount, Amount? OutputAmount, Amount? NetworkFee);
