using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.In.SSO.ChakadApp.DigitalSignatureReq.Helpers;

public static class CommonHelper
{
    public static string GetValStaticOrApiOption(DispatcherMessage dispatcherMessage, string key)
    {
        if (!dispatcherMessage.StaticValues.TryGetValue(key, out var val) || string.IsNullOrWhiteSpace(val))
            dispatcherMessage.ApiOptions.TryGetValue(key, out val);

        return val;
    }
}
