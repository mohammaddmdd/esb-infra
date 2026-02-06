using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;

namespace Mediator.ExceptionHandler.V21.Helpers;

public static class HeadersHelper
{
    public static void AddHeaders(ExceptionHandlerResponse response, Dictionary<string, string> keyValues)
    {
        foreach (var obj in keyValues)
            AddHeader(response, obj.Key, obj.Value);
    }

    private static void AddHeader(ExceptionHandlerResponse response, string headerKey, string headerValue)
    {
        var header = response.Headers.Keys.FirstOrDefault(x => x.Equals(headerKey, StringComparison.OrdinalIgnoreCase));

        if (string.IsNullOrWhiteSpace(header))
            response.Headers.Add(headerKey, headerValue);
        else
            response.Headers[header] =  headerValue ;
    }
}
