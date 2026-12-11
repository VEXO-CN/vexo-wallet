# Vexo Wallet

Vexo is an open-source, non-custodial Bitcoin wallet for Windows, Linux, and macOS. Your keys stay on your computer. The wallet routes its network traffic through Tor, synchronizes with compact block filters, and includes coin control and WabiSabi CoinJoin.

**Current release:** [0.10.14-beta](https://github.com/WalletVexo/WalletVexo/releases/tag/v0.10.14)

[![Version](https://img.shields.io/badge/version-0.10.14)](https://github.com/WalletVexo/WalletVexo/releases/tag/v0.10.14)
[![License](https://img.shields.io/badge/license-MIT-green)](https://github.com/WalletVexo/WalletVexo/blob/master/LICENSE.md)
[![Platform](https://img.shields.io/badge/platform-Windows%20%7C%20Linux%20%7C%20macOS-lightgrey)](#download)

0.10.14-beta is a pre-release build. Back up your recovery secret before you receive bitcoin, and download Vexo only from the official GitHub release.

## Download

The Windows package for this beta is a self-contained 64-bit executable. The .NET runtime is included in the file.

| Platform | File |
| --- | --- |
| Windows x64 | [VEXO-0.10.14-beta.exe](https://github.com/WalletVexo/WalletVexo/releases/download/v0.10.14-beta/VEXO-0.10.14-beta.exe) |

All published builds are listed on the [Releases](https://github.com/WalletVexo/WalletVexo/releases) page. Linux and macOS packages are produced from the same source when a release is published.

### Install on Windows

1. Open the [0.10.14-beta release](https://github.com/WalletVexo/WalletVexo/releases/tag/v0.10.14-beta).
2. Download **VEXO-0.10.14-beta.exe**.
3. Run the file. If Windows SmartScreen asks for confirmation, check that the download came from `github.com/WalletVexo/WalletVexo` and that the file name is exactly `VEXO-0.10.14-beta.exe`.
4. Create a new wallet, restore an existing one, or connect a hardware wallet.

Wallet files, filters, and logs stay in your user profile. Deleting the executable leaves that folder in place.

| System | Data directory |
| --- | --- |
| Windows | `%APPDATA%\WalletVexo\Client` |
| Linux and macOS | `~/.walletvexo/client` |

You can point Vexo at another folder with `--datadir=<path>` or the `VEXO_DATADIR` environment variable.

## Features

- **You hold the keys.** Vexo never has custody of your bitcoin. A lost recovery secret cannot be reset by anyone else.
- **Tor by default.** A bundled Tor client carries wallet traffic.
- **Light synchronization.** Compact block filters find your transactions without a full Bitcoin node. Bitcoin Core can be used as a backend when you want one.
- **Coin control.** Choose which coins to spend, label them, and read a privacy score for each coin.
- **CoinJoin.** WabiSabi rounds, automatic CoinJoin, and payments sent inside a CoinJoin.
- **Two backup formats.** A 12-word BIP39 recovery phrase, or a SLIP39 multi-share backup. Recovery accepts 12, 18, or 24 words, and Shamir shares.
- **Hardware wallets.** Coldcard, Trezor, Ledger Nano S, Ledger Nano S Plus, Ledger Nano X, BitBox02, Blockstream Jade, and KeepKey, through the bundled Hardware Wallet Interface.
- **Everyday sending.** Custom fees, labels, QR codes, replace-by-fee speedups, and cancellation of unconfirmed transactions.
- **Every public network.** Mainnet, TestNet, Signet, and RegTest.
- **Headless operation.** The daemon exposes a JSON-RPC interface for scripts and the bundled `wcli` client.

## Requirements

**To run the Windows release**

- 64-bit Windows 10 or Windows 11
- An internet connection
- Enough free disk space for block filters and wallet history

A hardware wallet also needs its own cable, firmware, and any driver the device vendor requires.

**To build from source**

- [.NET SDK 11.0.100](https://dotnet.microsoft.com/download) or a later 11.0 feature band (`global.json` pins the SDK)
- Git

## First start

On the welcome screen, pick one of three paths.

**New wallet.** Choose a single BIP39 phrase or a SLIP39 multi-share backup, then write the secret down and store it offline. Vexo cannot recover it for you. Add a passphrase only if you will remember it; the passphrase is part of the key and is not stored in the wallet file.

**Restore.** Enter the recovery words or the required SLIP39 shares. The wallet then scans the chain with compact block filters and shows coins that belong to that secret.

**Hardware wallet.** Connect the device, unlock it, and approve the prompt in Vexo. The private keys remain on the device. Vexo stores the public account data it needs to watch the chain and build transactions.

After the wallet opens, use **Receive** for a new address and **Send** to pay one. CoinJoin is available from the wallet once it has finished synchronizing.

## Privacy

Vexo is built so that ordinary use does not hand your addresses, balances, or transaction graph to a custodian.

- Network connections go through Tor.
- The wallet downloads block filters and then requests the blocks that match its own keys.
- CoinJoin breaks the common-input link between the coins you received and the coins you spend.
- Coin control and the privacy score show which coins are still tied to a previous payment.

Privacy improves when you avoid address reuse, label incoming payments, and let CoinJoin finish before you spend. Keep the recovery secret offline. CoinJoin covers the coins you mix; the backup and the machine you run Vexo on remain yours to protect.

## Build from source

Clone the repository and build the desktop app:

```bash
git clone https://github.com/WalletVexo/WalletVexo.git
cd WalletVexo
dotnet build WalletVexo.slnx
dotnet run --project WalletVexo.Fluent.Desktop/WalletVexo.Fluent.Desktop.csproj
```

Release publish for 64-bit Windows, matching the packaged build:

```bash
dotnet publish WalletVexo.Fluent.Desktop/WalletVexo.Fluent.Desktop.csproj --configuration Release --runtime win-x64 --self-contained true -p:SelfContained=true
```

For Linux or macOS, set `--runtime` to `linux-x64`, `linux-arm64`, `osx-x64`, or `osx-arm64`.

Run the unit tests:

```bash
dotnet test WalletVexo.Tests/WalletVexo.Tests.csproj
```

`Contrib/release.sh` is the script the release workflow uses to publish desktop, daemon, installer, Debian, and AppImage packages.

## Repository layout

| Project | Role |
| --- | --- |
| `WalletVexo` | Bitcoin protocol, wallet, Tor, filters, and CoinJoin client |
| `WalletVexo.Fluent` | Desktop interface |
| `WalletVexo.Fluent.Desktop` | Windows, Linux, and macOS application (`vexo`) |
| `WalletVexo.Daemon` | Headless wallet (`vexod`) and JSON-RPC server |
| `WalletVexo.Coordinator` | WabiSabi CoinJoin coordinator |
| `WalletVexo.Client` | Client configuration and RPC surface |
| `Contrib/CLI` | `wcli`, a small client for the daemon |
| `WalletVexo.Tests` | Unit tests |
| `WalletVexo.IntegrationTests` | Tests that run against a regtest node |

## Daemon and RPC

The daemon runs the same wallet engine without the desktop UI. Configuration in `Config.json` can also be set with `--switchname=value` or with an environment variable named `VEXO_SWITCHNAME`. Command-line values win over environment variables, which win over the config file.

```bash
vexod --network=testnet --usetor=true --jsonrpcserverenabled=true
```

Details are in [WalletVexo.Daemon/README.md](WalletVexo.Daemon/README.md) and [Contrib/CLI/README.md](Contrib/CLI/README.md). The RPC method list is in the [RPC documentation](https://docs.vexowallet.io/using-vexo/RPC.html).

## Documentation

- Website: [https://vexowallet.io/](https://vexowallet.io/)
- Documentation: [https://docs.vexowallet.io/](https://docs.vexowallet.io/)
- FAQ: [https://docs.vexowallet.io/FAQ/](https://docs.vexowallet.io/FAQ/)
- Onion service: `http://vexoukrxmkdgve5kynjztuovbg43uxcbcxn6y2okcrsg7gb6jdmbad.onion`
- Source: [https://github.com/WalletVexo/WalletVexo/](https://github.com/WalletVexo/WalletVexo/)

## Support

- Questions and setup help: [GitHub Discussions](https://github.com/WalletVexo/WalletVexo/discussions/5185)
- Bugs: [open an issue](https://github.com/WalletVexo/WalletVexo/issues/new?template=bug-report.md) and, when you can, attach logs from the data directory

When you report a problem, include the Vexo version (**0.10.14-beta**), your operating system, and whether the wallet is a software wallet or a hardware wallet. Leave recovery words, passphrases, and private keys out of the report.

## Security

Vexo is beta software. Review the release you run, keep an offline copy of your recovery secret, and use amounts you are prepared to manage yourself while this version is still in beta.

- Download `VEXO-0.10.14-beta.exe` from the [official release](https://github.com/WalletVexo/WalletVexo/releases/tag/v0.10.14-beta).
- Your recovery phrase, SLIP39 shares, and passphrase are the wallet. Anyone who has them can spend the bitcoin.
- Vexo cannot restore a secret you did not back up.
- A hardware wallet still needs you to confirm the address and the amount on the device.

## License

Vexo is released under the [MIT License](LICENSE.md).

Third-party components, including Avalonia, NBitcoin, Tor, and the Hardware Wallet Interface, are listed with their licenses in [NOTICE.md](NOTICE.md).
