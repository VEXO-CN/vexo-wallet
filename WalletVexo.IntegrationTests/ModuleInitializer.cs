using System.Runtime.CompilerServices;

namespace WalletVexo.IntegrationTests;

public static class ModuleInitializer
{
	[ModuleInitializer]
	internal static void Initialize()
	{
		// Make sure that WalletVexo.ModuleInitializer is initialized before running the tests.
		RuntimeHelpers.RunClassConstructor(typeof(WalletVexo.ModuleInitializer).TypeHandle);
	}
}
