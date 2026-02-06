using OpenTelemetry;
using OpenTelemetry.Instrumentation.StackExchangeRedis;
using StackExchange.Redis;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace ServiceBus.ApiGateway.Core.Infra.Observability;

public static class ObservabilityHelper
{
	private static ActivitySource ActivitySource;
	private static StackExchangeRedisInstrumentation _redisInstrumentation;
	private static ObservabilityConfigurations _obsvConfigs = new();

	public static bool IsServiceEnable => _obsvConfigs.IsEnabled;
	public static string TraceContextKey => "traceparent";
	public static string TraceStateKey => "tracestate";
	public static string NodeKey { get; private set; }
	public static string ServiceName { get; private set; }

	internal static void Init(string nodeType, ObservabilityConfigurations obsvConfigs)
	{
		_obsvConfigs = obsvConfigs;
		ServiceName = $"{obsvConfigs.PrefixServiceName}{nodeType}";
		ActivitySource = new(ServiceName);
	}

	public static void SetNodeKey(string nodeKey)
	{
		NodeKey = nodeKey;
	}

	public static Activity GetCurrentActivity()
	{
		return Activity.Current;
	}

	/// <summary>
	/// ALWAYS check the returned activity for null before using it
	/// </summary>
	public static Activity AddToTrace(string title, ActivityKind activityKind = ActivityKind.Internal,
		ActivityPriority tracePriority = ActivityPriority.Low,
		IEnumerable<KeyValuePair<string, object>> tags = null,
		[CallerFilePath] string callerFileName = default,
		[CallerMemberName] string callerMethodName = default,
		[CallerLineNumber] int callerlineNumber = default)
	{
		if (!IsServiceEnable)
			return null;

		if (_obsvConfigs.MinimumActivityPriority > tracePriority)
			return null;

		var parentActivityContext = GetCurrentActivity()?.Context;
		var activity = ActivitySource.StartActivity($"{title}", activityKind, parentActivityContext.GetValueOrDefault(), tags);

		if (activity != null)
		{
			activity.SetActivityTag("callStack", $"{callerFileName}:{callerMethodName}:{callerlineNumber}");
			activity.SetNodeKeyTag();

		}

		return activity;
	}

	/// <summary>
	/// ALWAYS check the returned activity for null before using it
	/// </summary>
	public static Activity AddToTrace(ActivityContext? activityContext, string title, ActivityKind activityKind = ActivityKind.Internal,
		ActivityPriority tracePriority = ActivityPriority.Low,
		IEnumerable<KeyValuePair<string, object>> tags = null,
		[CallerFilePath] string callerFileName = default,
		[CallerMemberName] string callerMethodName = default,
		[CallerLineNumber] int callerlineNumber = default)
	{
		if (!IsServiceEnable || !activityContext.HasValue)
			return null;

		if (_obsvConfigs.MinimumActivityPriority > tracePriority)
			return null;

		var activity = ActivitySource.StartActivity($"{title}", ActivityKind.Internal, activityContext.Value, tags);

		if (activity != null)
		{
			activity.SetActivityTag("callStack", $"{callerFileName}:{callerMethodName}:{callerlineNumber}");
			activity.SetNodeKeyTag();

		}

		return activity;
	}

	public static void StopActivity(Activity activity)
	{
		activity?.Stop();
	}

	public static void AddException(Activity activity, System.Exception exception)
	{
		if (!IsServiceEnable)
			return;

		if (activity == null)
			return;

		activity.AddException(exception);
	}

	public static void SetBaggage(string key, string value)
	{
		if (!IsServiceEnable)
			return;

		Baggage.SetBaggage(key, value);
	}

	public static void SetBaggage(Baggage baggage)
	{
		if (!IsServiceEnable)
			return;

		Baggage.Current = baggage;
	}

	public static void SetActivityTag(Activity activity, string key, object value)
	{
		if (!IsServiceEnable)
			return;

		activity?.SetTag(key, value);
	}

	public static Activity AddActivityEvent(Activity activity, string eventName, DateTimeOffset timestamp = default)
	{
		if (!IsServiceEnable)
			return null;

		activity?.AddEvent(new ActivityEvent(eventName, timestamp));
		return activity;
	}

	public static void SetRedisInstrumentation(StackExchangeRedisInstrumentation redisInstrumentation)
	{
		_redisInstrumentation = redisInstrumentation;
	}

	public static void AddRedisConnection(IConnectionMultiplexer connection)
	{
		if (!IsServiceEnable)
			return;

		_redisInstrumentation.AddConnection(connection);
	}
}