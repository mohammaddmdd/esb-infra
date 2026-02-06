using Apache.NMS;
using OpenTelemetry.Context.Propagation;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.QueueProvider.Models;
using System.Diagnostics;

namespace ServiceBus.QueueProvider.Observability;

public static class ObservabilityExtensions
{
	private static TraceContextPropagator Propagator = new();

	public static PropagationContext ExtractPropagationContextFromQueueMessage(this IPrimitiveMap properties)
	{
		if (!ObservabilityHelper.IsServiceEnable)
			return default;

		var context = Propagator.Extract(default, properties, ExtractQueueMessageProperties);
		ObservabilityHelper.SetBaggage(context.Baggage);
		return context;
	}

	public static Activity AddConsumeMessageToTrace(this IMessage message)
	{
		if (!ObservabilityHelper.IsServiceEnable)
			return null;

		if (message == null || message.Properties == null)
			return null;

		PropagationContext propagationContext = message.Properties.ExtractPropagationContextFromQueueMessage();
		var activity = ObservabilityHelper.AddToTrace(propagationContext.ActivityContext, $"MessageDestination {message?.NMSDestination}");

		activity?.WriteQueueMessageInfoOnActivity(message);

		return activity;
	}

	public static void WriteActivityTraceInfoOnQueueMessage(this Activity activity, ITextMessage message)
	{
		if (!ObservabilityHelper.IsServiceEnable || message == null || activity == null)
			return;

		message.Properties[ObservabilityHelper.TraceContextKey] = activity.Id;
		if (activity.TraceStateString != null)
		{
			message.Properties[ObservabilityHelper.TraceStateKey] = activity.TraceStateString;
		}
	}

	public static void WriteActivityTraceInfoOnQueueMessage(this Activity activity, QueueReplyMessage message)
	{
		if (!ObservabilityHelper.IsServiceEnable || message == null || activity == null)
			return;

		message.Properties ??= new();
		message.Properties.Add(new() { Name = ObservabilityHelper.TraceContextKey, Value = activity.Id, Type = ActiveMqPropertyType.String });

		if (activity.TraceStateString != null)
		{
			message.Properties.Add(new() { Name = ObservabilityHelper.TraceStateKey, Value = activity.TraceStateString, Type = ActiveMqPropertyType.String });
		}
	}

	public static void WriteQueueMessageInfoOnActivity(this Activity activity, IMessage message)
	{
		if (!ObservabilityHelper.IsServiceEnable || message == null || activity == null)
			return;

		activity.SetActivityTag("message.correlationId", message.NMSCorrelationID);
		activity.SetActivityTag("message.timeToLive", message.NMSTimeToLive.ToString());
		activity.SetActivityTag("message.priority", message.NMSPriority.ToString());
		activity.SetActivityTag("message.deliveryMode", message.NMSDeliveryMode.ToString());
		activity.SetActivityTag("message.timestamp", message.NMSTimestamp.ToString());
		activity.SetActivityTag("message.destination", message.NMSDestination?.ToString());
		activity.SetActivityTag("message.type", message.NMSType);
		activity.SetActivityTag("message.replyTo", message.NMSReplyTo?.ToString());
		activity.SetActivityTag("message.messageId", message.NMSMessageId);

		if (message.Properties == null)
			return;

		foreach (var key in message.Properties.Keys)
		{
			activity.SetActivityTag(key.ToString(), message.Properties[key.ToString()]);
		}
	}

	private static IEnumerable<string> ExtractQueueMessageProperties(IPrimitiveMap props, string key)
	{
		try
		{
			var value = props.GetString(key);

			if (!string.IsNullOrWhiteSpace(value))
				return [value];
		}
		catch (Exception ex)
		{
			throw;
		}

		return Enumerable.Empty<string>();
	}
}