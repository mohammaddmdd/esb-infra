using Microsoft.Extensions.Logging;
using System.Diagnostics.Tracing;
using static ServiceBus.ApiGateway.Core.Infra.Observability.ObservabilityConfigurations;

namespace ServiceBus.ApiGateway.Core.Infra.Observability
{
	internal class ObservabilityEventSourceListener : EventListener
	{
		private readonly ILogger _logger;
		private InternalEventLevel _eventLevel;
		private const string LogCategoryName = "OpenTelemetry.Diagnostics"; // this is used in serilog config json file

		internal ObservabilityEventSourceListener(ILoggerFactory loggerFactory, InternalEventLevel eventLevel)
		{
			// Create a logger with a specific category name for easier filtering
			_logger = loggerFactory.CreateLogger(LogCategoryName);

			_eventLevel = eventLevel;
		}

		protected override void OnEventSourceCreated(EventSource eventSource)
		{
			if (eventSource.Name.StartsWith("OpenTelemetry-"))
			{
				EnableEvents(eventSource, (EventLevel)_eventLevel);
			}
		}

		protected override void OnEventWritten(EventWrittenEventArgs eventData)
		{
			var message = FormatEventMessage(eventData);
			var fullMessage = $"[{eventData.EventSource.Name}] {message}";

			_logger.LogDebug(fullMessage);
		}

		private static string FormatEventMessage(EventWrittenEventArgs eventData)
		{
			try
			{
				// If there's a message template and payload, try to format it
				if (!string.IsNullOrEmpty(eventData.Message) && eventData.Payload != null && eventData.Payload.Count > 0)
				{
					return string.Format(eventData.Message, eventData.Payload.ToArray());
				}

				// Fallback to just the message template
				return eventData.Message ?? $"Event {eventData.EventId} (no message)";
			}
			catch (FormatException)
			{
				// If formatting fails, return the template with payload info
				var payloadInfo = eventData.Payload != null ?
					string.Join(", ", eventData.Payload.Select(p => p?.ToString() ?? "null")) :
					"no payload";

				return $"{eventData.Message} [Payload: {payloadInfo}]";
			}
			catch (System.Exception ex)
			{
				return $"{eventData.Message} [Format error: {ex.Message}]";
			}
		}
	}
}