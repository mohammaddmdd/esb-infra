//using Microsoft.Extensions.Logging;
//using ServiceBus.ApiGateway.Core.Business.Options;

//namespace Infrastructures.CircuitBreaker.ConfigProvider
//{
//    internal static class ConfigableLog
//    {
//        internal static void CircuitBreakerConfigableLogInformation(this ILogger logger, string content)
//        {
//            if (!SystemSettings.RequestManagerOptions.CircuitBreakerLogInfoActivation)
//                return;

//            logger.LogInformation(content);
//        }
//    }

//}
