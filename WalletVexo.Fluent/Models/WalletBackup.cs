using NBitcoin;
using WalletVexo.Blockchain.Keys;
using WalletVexo.Wallets.Slip39;

namespace WalletVexo.Fluent.Models;

public abstract record WalletBackup(string Password);

public record RecoveryWordsBackup(
	string Password,
	Mnemonic Mnemonic) : WalletBackup(Password);

public record MultiShareBackupSettings(
	byte Threshold = WalletGenerator.DefaultShamirThreshold,
	byte Shares = WalletGenerator.DefaultShamirShares);

public record MultiShareBackup(
	MultiShareBackupSettings Settings,
	string Password,
	Share[] Shares,
	byte CurrentShare = 0,
	byte CurrentSharePage = 0) : WalletBackup(Password);
