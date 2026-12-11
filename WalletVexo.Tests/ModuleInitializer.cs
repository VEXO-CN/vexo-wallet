using System.IO;
using System.Runtime.CompilerServices;
using WalletVexo.Logging;
using WalletVexo.Tests.Helpers;

namespace WalletVexo.Tests;

public static class ModuleInitializer
{
	[ModuleInitializer]
	internal static void Initialize()
	{
		// Make sure that WalletVexo.ModuleInitializer is initialized before running the tests.
		RuntimeHelpers.RunClassConstructor(typeof(WalletVexo.ModuleInitializer).TypeHandle);

		Logger.Configure(Path.Combine(Common.DataDir, "Logs.txt"), LogLevel.Info, [LogMode.Debug, LogMode.File]);
	}
}
