using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.Infra.NodeControlUnit.Jobs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.NodeControlUnit;

public static class NodeControlServiceProvider
{
	public static IServiceCollection AddNodeControlService(this IServiceCollection services, IConfiguration config)
	{
		services.AddSingleton<NodeControlManager>();
		var _nodeControlUnitConfiguration = new NodeControlUnitConfiguration();
		_nodeControlUnitConfiguration.Set(config.GetSection("NodeControlUnit").Get<NodeControlUnitConfiguration>());
		services.AddSingleton(_ => _nodeControlUnitConfiguration);
		//services.AddHostedService<NodeControlManagerHostedService>();
		//services.AddSingleton<AnalyticsRecorderJob>();
		//services.AddSingleton<HealthCheckConsumersJob>();

		return services;
	}
}
