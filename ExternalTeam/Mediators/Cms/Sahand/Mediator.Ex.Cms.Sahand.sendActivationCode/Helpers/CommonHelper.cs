using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.Cms.Sahand.SendActivationCode.Helpers
{
    public static class CommonHelper
    {
        public static bool IsStringInUpper(string input)
        {
            for (int i = 0; i < input.Length; i++)
            {
                if (Char.IsLetter(input[i]) && !Char.IsUpper(input[i]))
                    return false;
            }
            return true;
        }
        public static string GetConfig(this DispatcherMessage dispatcherMessage, string key)
        {
            if (dispatcherMessage.StaticValues.TryGetValue(key, out var val) && !string.IsNullOrWhiteSpace(val))
                return val;
            else
                return dispatcherMessage.ApiOptions[key];
        }
    }
}
