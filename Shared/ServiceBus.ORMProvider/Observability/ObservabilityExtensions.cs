using Dapper;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using System.Diagnostics;

namespace ServiceBus.ORMProvider.Observability;

public static class ObservabilityExtensions
{
	public static void SetActivityTags(this Activity activity, DynamicParameters parameters, string tagsKeyPrefix = "")
	{
		if (!ObservabilityHelper.IsServiceEnable || activity == null || parameters == null)
			return;

		foreach (var key in parameters.ParameterNames)
		{
			var value = parameters.Get<string>(key);
			if (!string.IsNullOrEmpty(value))
			{
				activity.SetActivityTag(tagsKeyPrefix + key, value);
			}
		}
	}
}