using Microsoft.Extensions.Logging;
using System.Buffers;
using System.ComponentModel;

namespace ServiceBus.ApiGateway.Core.Infra.Log;

public enum LogState
{
	[Description("Information")] Info = 0,
	[Description("Debug")] Debug = 1,
	[Description("Trace")] Trace = 2,
	[Description("خاموش")] Off = 3
}


public static class LogStateExtentions 
{
    public static void LogWithState(
        this ILogger logger,
        string message,
        LogState? logState,
        EventId? eventId = null)
    {
        if (logger == null) return;
        switch (logState)
        {
            case LogState.Info:
                if (eventId.HasValue)
                    logger.LogInformation(eventId.Value, message);
                else
                    logger.LogInformation(message);
                break;

            case null:
            case LogState.Debug:
                if (eventId.HasValue)
                    logger.LogDebug(eventId.Value, message);
                else
                    logger.LogDebug(message);
                break;

            case LogState.Trace:
                if (eventId.HasValue)
                    logger.LogTrace(eventId.Value, message);
                else
                    logger.LogTrace(message);
                break;

            case LogState.Off:
                break;

            default:
                logger.LogError($"Invalid LogState {logState} provided for message: {message}");
                break;
        }
    }

    public static void LogWithState(
        this ILogger logger,
        string message,
        LogState? logState,
        params object[] args)
    {
        switch (logState)
        {
            case LogState.Info:
                logger.LogInformation(message, args);
                break;

            case LogState.Debug:
                logger.LogDebug(message, args);
                break;

            case LogState.Trace:
                logger.LogTrace(message, args);
                break;

            case LogState.Off:
                break;

            default:
                logger.LogError($"Invalid LogState {logState} provided for message: {message}");
                break;
        }
    }
}

