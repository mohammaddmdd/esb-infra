using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Instrumentation.EntityFrameworkCore;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Data.Common;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
namespace ServiceBus.ApiGateway.Core.Infra.Observability;

public static class ObservabilityServiceExtension
{
	public static IServiceCollection SetupObservability(this IServiceCollection services, string nodeType, IConfiguration configuration, ILoggerFactory loggerFactory = null)
	{
		var section = configuration.GetSection(nameof(ObservabilityConfigurations));

		var obsvConfigs = section.Get<ObservabilityConfigurations>();

		services.Configure<ObservabilityConfigurations>(section);

		var logger = loggerFactory?.CreateLogger(typeof(ObservabilityServiceExtension));
		logger?.LogInformation("Observability is enabled: {0}", obsvConfigs.IsEnabled);

		if (!obsvConfigs.IsEnabled)
			return services;

		logger?.LogInformation("Observability configurations: {0}", JsonSerializer.Serialize(obsvConfigs, new JsonSerializerOptions { WriteIndented = true }));

		if (obsvConfigs.InternalLogsEnabled)
		{
			services.AddSingleton(new ObservabilityEventSourceListener(loggerFactory, obsvConfigs.InternalLogLevel));
		}

		ObservabilityHelper.Init(nodeType, obsvConfigs);

		var srvProvider = services.BuildServiceProvider();
		var env = srvProvider.GetRequiredService<IWebHostEnvironment>();

		services.Configure<EntityFrameworkInstrumentationOptions>(options =>
		{
			options.EnrichWithIDbCommand = (activity, command) =>
			{
				activity.DisplayName = "db operation";
				activity.SetActivityTag("db.name", command.Connection.Database);
				activity.SetNodeKeyTag();

				if (obsvConfigs.ShowDbQueryText)
				{
					activity.SetActivityTag("query", command.CommandText);

					var parameterPairs = command.Parameters as DbParameterCollection;

					StringBuilder parametersString = new();

					for (int i = 0; i < parameterPairs.Count; i++)
					{
						parametersString.AppendLine($"name:\"{parameterPairs[i].ParameterName}\", value:\"{parameterPairs[i].Value}\"");
					}

					activity.SetActivityTag("query_parameters", parametersString);
				}
			};
		});

		var builder = services.AddOpenTelemetry()
			.WithLogging(logging =>
			{
				logging.AddOtlpExporter(options =>
				{
					options.Endpoint = new Uri(obsvConfigs.OtlpEndpoint);
					options.Protocol = (OtlpExportProtocol)obsvConfigs.OtlpProtocol;
				});
			})
			.WithTracing(b =>
			{
				b.AddSource(ObservabilityHelper.ServiceName)
					.SetResourceBuilder(ResourceBuilder.CreateDefault()
					.AddService(ObservabilityHelper.ServiceName))
					.SetSampler(new TraceIdRatioBasedSampler(obsvConfigs.SampleRate))
					.AddEntityFrameworkCoreInstrumentation()
					.AddRedisInstrumentation(options =>
					{
						options.Enrich = (activity, command) =>
						{
							activity.DisplayName = activity.DisplayName + " cache";
							activity.SetNodeKeyTag();
							activity.SetActivityTag("endpoint", command.EndPoint);
						};
					})
					.ConfigureRedisInstrumentation(instrumentation =>
					{
						ObservabilityHelper.SetRedisInstrumentation(instrumentation);
					})
					.AddAspNetCoreInstrumentation(options =>
					{
						options.Filter = (httpContext) =>
						{
							var url = httpContext.Request?.Path.Value.ToString();
							return !ShouldBeExcluded(nodeType, obsvConfigs, url);
						};
						options.EnrichWithHttpRequest = (activity, request) =>
						{
							activity.DisplayName = activity.DisplayName + " " + request.Path.Value?.ToString();
							activity.SetNodeKeyTag();
						};
					})
					.AddHttpClientInstrumentation(options =>
					{
						options.FilterHttpRequestMessage = (request) =>
						{
							var url = request.RequestUri?.ToString();
							return !ShouldBeExcluded(nodeType, obsvConfigs, url);
						};

						options.EnrichWithHttpRequestMessage = (activity, request) =>
						{
							activity.DisplayName = activity.DisplayName + " " + request.RequestUri.AbsolutePath;
							activity.SetNodeKeyTag();
						};
					})
					.AddOtlpExporter(options =>
					{
						options.Endpoint = new Uri(obsvConfigs.OtlpEndpoint);
						options.Protocol = (OtlpExportProtocol)obsvConfigs.OtlpProtocol;
						options.HttpClientFactory = () =>
						{
							var handler = new SocketsHttpHandler
							{
								PooledConnectionLifetime = obsvConfigs.HttpHandlerConfigs.PooledConnectionLifetime,
								PooledConnectionIdleTimeout = obsvConfigs.HttpHandlerConfigs.PooledConnectionIdleTimeout,
								MaxConnectionsPerServer = obsvConfigs.HttpHandlerConfigs.MaxConnectionsPerServer,
								EnableMultipleHttp2Connections = obsvConfigs.HttpHandlerConfigs.EnableMultipleHttp2Connections

							};
							return new HttpClient(handler);
						};
						options.BatchExportProcessorOptions = new BatchExportProcessorOptions<Activity>
						{
							MaxQueueSize = obsvConfigs.BatchExportConfigs.MaxQueueSize,
							ScheduledDelayMilliseconds = obsvConfigs.BatchExportConfigs.ScheduledDelayMilliseconds,
							ExporterTimeoutMilliseconds = obsvConfigs.BatchExportConfigs.ExporterTimeoutMilliseconds,
							MaxExportBatchSize = obsvConfigs.BatchExportConfigs.MaxExportBatchSize
						};
					});

				if (env.IsDevelopment())
				{
					b.AddConsoleExporter();
				}
			});

		if (obsvConfigs.IsMetricsEnabled)
		{
			builder.WithMetrics(metrics =>
			{
				metrics
				.AddAspNetCoreInstrumentation()
				.AddRuntimeInstrumentation()
				.AddProcessInstrumentation()
				.AddHttpClientInstrumentation()
				.AddOtlpExporter(options =>
				{
					options.Endpoint = new Uri(obsvConfigs.OtlpEndpoint);
					options.Protocol = OtlpExportProtocol.Grpc;
				});

				if (env.IsDevelopment())
				{
					metrics.AddConsoleExporter();
				}
			});
		}

		return services;
	}

	public static void AddObservabilityLog(this ILoggingBuilder logging, IConfiguration configuration)
	{
		bool isObservabilityEnabled = configuration
					.GetSection(nameof(ObservabilityConfigurations))
					.GetValue<bool>(nameof(ObservabilityConfigurations.IsEnabled));

		if (isObservabilityEnabled)
		{
			logging.Configure(options =>
			{
				options.ActivityTrackingOptions = ActivityTrackingOptions.TraceId | ActivityTrackingOptions.SpanId;
			});
		}
	}

	private static bool ShouldBeExcluded(string appName, ObservabilityConfigurations oTelConfigs, string url)
	{
		string matchedAppUrls = null;
		bool foundMatchedAppUrlskey;
		if (oTelConfigs.ExcludedUrls == null)
		{
			foundMatchedAppUrlskey = false;
		}
		else
		{
			foundMatchedAppUrlskey = oTelConfigs.ExcludedUrls.TryGetValue(appName, out matchedAppUrls);
		}

		bool shouldBeExcluded = false;

		if (foundMatchedAppUrlskey)
		{
			string[] urls = matchedAppUrls.Split(',');

			shouldBeExcluded = urls != null && urls.Any() && urls.Contains(url);

			if (shouldBeExcluded)
				return true;
		}

		string matchedAppUrlPaths = null;
		bool foundMatchedAppUrlPathskey;
		if (oTelConfigs.ExcludedUrlPaths == null)
		{
			foundMatchedAppUrlPathskey = false;
		}
		else
		{
			foundMatchedAppUrlPathskey = oTelConfigs.ExcludedUrlPaths.TryGetValue(appName, out matchedAppUrlPaths);
		}

		if (foundMatchedAppUrlPathskey)
		{
			string[] urlPaths = matchedAppUrlPaths.Split(',');

			shouldBeExcluded = urlPaths != null && urlPaths.Any() && urlPaths.Any(x => url.Contains(x));
		}

		return shouldBeExcluded;
	}
}