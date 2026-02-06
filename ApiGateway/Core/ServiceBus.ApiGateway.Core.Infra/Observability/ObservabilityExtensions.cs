using SharedLibrary_Temp;
using System.Diagnostics;

namespace ServiceBus.ApiGateway.Core.Infra.Observability;

public static class ObservabilityExtensions
{
	public static void SetActivityTag(this Activity activity, string key, object value)
	{
		ObservabilityHelper.SetActivityTag(activity, key, value);
	}

	public static void StopActivity(this Activity activity)
	{
		ObservabilityHelper.StopActivity(activity);
	}

	public static void AddActivityException(this Activity activity, System.Exception exception)
	{
		ObservabilityHelper.AddException(activity, exception);
	}

	public static void SetNodeKeyTag(this Activity activity)
	{
		activity?.SetActivityTag("nodeKey", ObservabilityHelper.NodeKey);
	}

	public static void SetActivityTags(this Activity activity, IDictionary<string, object> parameters, string tagsKeyPrefix = "")
	{
		if (!ObservabilityHelper.IsServiceEnable || activity == null || parameters == null)
			return;

		foreach (var key in parameters.Keys)
		{
			activity.SetActivityTag(tagsKeyPrefix + key, parameters.GetValue(key).ToSafeString());
		}
	}

	public static Activity AddActivityEvent(this Activity activity, string eventName, DateTimeOffset timestamp = default)
	{
		return ObservabilityHelper.AddActivityEvent(activity, eventName, timestamp);
	}
}