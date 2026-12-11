Vexo Daemon
=============

Vexo daemon is a _headless_ Vexo wallet designed to minimize the usage of resources (CPU, GPU, Memory, Bandwidth) with the goal of
making it more suitable for running all the time in the background.

## Configuration

All configuration options available via `Config.json` file are also available as command line arguments and environment variables:

### Command Line and Environment variables

* Command line switches have the form `--switch_name=value` where _switch_name_ is the same name that is used in the config file (case insensitive).
* Environment variables have the form `VEXO_SWITCHNAME` where _SWITCHNAME_ is the same name that is used in the config file.

A few examples:

| Config file                | Command line                | Environment variable             |
|----------------------------|-----------------------------|----------------------------------|
| Network: "TestNet"         | --network=testnet           | VEXO_NETWORK=testnet           |
| JsonRpcServerEnabled: true | --jsonrpcserverenabled=true | VEXO_JSONRPCSERVERENABLED=true |
| UseTor: true               | --usetor=true               | VEXO_USETOR=true               |
| DustThreshold: "0.00005"   | --dustthreshold=0.00005     | VEXO_DUSTTHRESHOLD=0.00005     |

### Values precedence

* **Values passed by command line arguments** have the highest precedence and override values in environment variables and those specified in config files.
* **Values stored in environment variables** have higher precedence than those in config file and lower precedence than the ones pass by command line.
* **Values stored in config file** have the lower precedence.

### Special values

There are a few special switches that are not present in the `Config.json` file and are only available using command line and/or variable environment:

* **LogLevel** to specify the level of detail used during logging
* **DataDir** to specify the path to the directory used during runtime.
* **BlockOnly** to instruct vexo to ignore p2p transactions
* **Wallet** to instruct vexo to open a wallet automatically after started.

### Examples

Run Vexo and connect to the testnet Bitcoin network with Tor disabled and accept JSON RPC calls. Store everything in `$HOME/temp/vexo-1`.

```bash
$ vexo.daemon --usetor=false --datadir="$HOME/temp/vexo-1" --network=testnet --jsonrpcserverenabled=true --blockonly=true
```

Run Vexo Daemon and connect to the testnet Bitcoin network.

```bash
$ VEXO_NETWORK=testnet vexo.daemon
```

Run Vexo and open two wallets: AliceWallet and BobWallet

```bash
$ vexo.daemon --wallet=AliceWallet --wallet=BobWallet
```

### Version

```bash
$ vexo.daemon --version
Vexo Daemon 2.0.3.0
```

### Usage

To interact with the daemon, use the [RPC server](https://docs.vexowallet.io/using-vexo/RPC.html) or the [wcli script](https://github.com/WalletVexo/WalletVexo/tree/master/Contrib/CLI).
