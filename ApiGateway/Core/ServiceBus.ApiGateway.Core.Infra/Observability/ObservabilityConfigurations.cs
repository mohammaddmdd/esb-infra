namespace ServiceBus.ApiGateway.Core.Infra.Observability;

public class ObservabilityConfigurations
{
	/// <summary>
	/// switch flag for whole service
	/// </summary>
	public bool IsEnabled { get; set; }

	/// <summary>
	/// switch flag for metrics service
	/// </summary>
	public bool IsMetricsEnabled { get; set; }

	public ActivityPriority MinimumActivityPriority { get; set; } = ActivityPriority.Low;

	public string PrefixServiceName { get; set; }
	public string OtlpEndpoint { get; set; }
	public bool ShowDbQueryText { get; set; }
	public double SampleRate { get; set; } = 0.1;
	public ExportProtocol OtlpProtocol { get; set; }
	public bool InternalLogsEnabled { get; set; }
	public InternalEventLevel InternalLogLevel { get; set; } = InternalEventLevel.Informational;
	public Dictionary<string, string> ExcludedUrls { get; set; }
	public Dictionary<string, string> ExcludedUrlPaths { get; set; }
	public HttpHandlerConfigurations HttpHandlerConfigs { get; set; } = new();
	public BatchExportConfigurations BatchExportConfigs { get; set; } = new();

	public class HttpHandlerConfigurations
	{
		/// <summary>
		/// How long a connection can stay open in the pool
		/// </summary>
		public TimeSpan PooledConnectionLifetime { get; set; } = TimeSpan.FromMinutes(3);

		/// <summary>
		/// How long an idle connection stays in the pool
		/// </summary>
		public TimeSpan PooledConnectionIdleTimeout { get; set; } = TimeSpan.FromMinutes(2);

		/// <summary>
		/// Maximum concurrent connections to the APM server
		/// </summary>
		public int MaxConnectionsPerServer { get; set; } = 10;

		/// <summary>
		///	Gets or sets a value that indicates whether additional HTTP/2 connections can
		/// be established to the same server when the maximum number of concurrent streams
		/// is reached on all existing connections.
		/// </summary>
		public bool EnableMultipleHttp2Connections { get; set; } = true;
	}

	public class BatchExportConfigurations
	{
		/// <summary>
		/// Maximum number of spans in queue before dropping
		/// </summary>
		public int MaxQueueSize { get; set; } = 2048;

		/// <summary>
		/// Time interval between batch exports (milliseconds)
		/// </summary>
		public int ScheduledDelayMilliseconds { get; set; } = 4000;

		/// <summary>
		/// Maximum time allowed for export before cancellation
		/// </summary>
		public int ExporterTimeoutMilliseconds { get; set; } = 20000;

		/// <summary>
		/// Maximum number of spans to export in a single batch
		/// </summary>
		public int MaxExportBatchSize { get; set; } = 512;
	}

	public enum ExportProtocol
	{
		/// <summary>
		/// OTLP over gRPC (corresponds to 'grpc' Protocol configuration option). Used as default.
		/// </summary>
		Grpc = 0,

		/// <summary>
		/// OTLP over HTTP with protobuf payloads (corresponds to 'http/protobuf' Protocol configuration option).
		/// </summary>
		HttpProtobuf = 1,
	}

	public enum InternalEventLevel
	{
		/// <summary>
		///		No level filtering is done on the event. When used as a level filter for enabling
		///     events, for example in EventListener.EnableEvents(), events of all levels will
		///     be included.
		/// </summary>
		LogAlways = 0,

		/// <summary>
		///     This level corresponds to a critical error, which is a serious error that has
		///     caused a major failure.
		/// </summary>
		Critical = 1,

		/// <summary>
		/// This level adds standard errors that signify a problem.
		/// </summary>
		Error = 2,

		/// <summary>
		/// This level adds warning events (for example, events that are published because
		///     a disk is nearing full capacity).
		/// </summary>
		Warning = 3,

		/// <summary>
		/// This level adds informational events or messages that are not errors. These events
		//     can help trace the progress or state of an application.
		/// </summary>
		Informational = 4,

		/// <summary>
		/// This level adds lengthy events or messages. It causes all events to be logged.
		/// </summary>
		Verbose = 5
	}
}