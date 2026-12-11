using NBitcoin;
using System.Collections.Generic;
using WalletVexo.Blockchain.Analysis.Clustering;
using WalletVexo.Blockchain.TransactionBuilding;
using WalletVexo.Blockchain.TransactionOutputs;
using WalletVexo.Fluent.Extensions;

namespace WalletVexo.Fluent.Models.Transactions;

// TODO: Case Types should be nested inside the base, and remove the "Suggestion" Suffix
// Avalonia XAML currently does not support {x:Type} references to nested types (https://github.com/AvaloniaUI/Avalonia/issues/2725)
// Revisit this after Avalonia V11 upgrade
public abstract record PrivacySuggestion(UnsignedTransactionResult? UnsignedTransaction) : PrivacyItem();

public record LabelManagementSuggestion(UnsignedTransactionResult? Transaction = null, LabelsArray? NewLabels = null) : PrivacySuggestion(Transaction);

public record FullPrivacySuggestion(UnsignedTransactionResult UnsignedTransaction, decimal Difference, string DifferenceText, string DifferenceAmountText, IEnumerable<SmartCoin> Coins, bool IsChangeless) : PrivacySuggestion(UnsignedTransaction);

public record BetterPrivacySuggestion(UnsignedTransactionResult UnsignedTransaction, string DifferenceText, string DifferenceAmountText, IEnumerable<SmartCoin> Coins, bool IsChangeless) : PrivacySuggestion(UnsignedTransaction);

public record ChangeAvoidanceSuggestion(UnsignedTransactionResult UnsignedTransaction, decimal Difference, string DifferenceText, string DifferenceAmountText, bool IsMore, bool IsLess) : PrivacySuggestion(UnsignedTransaction)
{
    public Money GetAmount(Destination destination) => UnsignedTransaction!.CalculateDestinationAmount(destination);

    public bool IsSameAmount => !IsMore && !IsLess;
}
