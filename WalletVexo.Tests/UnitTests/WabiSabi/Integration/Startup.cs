using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NBitcoin;
using WalletVexo.Cache;
using WalletVexo.Coordinator;
using WalletVexo.Coordinator.Controllers;
using WalletVexo.Serialization;

namespace WalletVexo.Tests.UnitTests.WabiSabi.Integration;

public class Startup
{
	public Startup(IConfiguration configuration)
	{
		Configuration = configuration;
	}

	public IConfiguration Configuration { get; }

	public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
	{
		app.UseRouting();
		app.UseEndpoints(endpoints => endpoints.MapControllers());
	}

	public void ConfigureServices(IServiceCollection services)
	{
		var backendAssembly = typeof(WabiSabiController).Assembly;
		services.AddSingleton<IdempotencyRequestCache>();
		services
			.AddMvc(options =>
			{
				options.InputFormatters.Insert(0, new VexoJsonInputFormatter(Decode.CoordinatorMessageFromStreamAsync));
				options.OutputFormatters.Insert(0, new VexoJsonOutputFormatter(Encode.CoordinatorMessage));
				options.ModelMetadataDetailsProviders.Add(new SuppressChildValidationMetadataProvider(typeof(Script)));
			})
			.ConfigureApplicationPartManager(manager => manager.FeatureProviders.Add(new ControllerProvider()))
			.AddApplicationPart(backendAssembly);
	}
}
public class ControllerProvider : ControllerFeatureProvider
{
    protected override bool IsController(TypeInfo typeInfo)
    {
	    return typeInfo.Name.Contains(nameof(WabiSabiController));
    }
}
