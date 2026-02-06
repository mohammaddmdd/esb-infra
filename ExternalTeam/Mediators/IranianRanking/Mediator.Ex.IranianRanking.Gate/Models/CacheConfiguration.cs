using Mediator.Ex.IranianRanking.Gate.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Ex.IranianRanking.Gate.Models
{
    public class CacheConfiguration
    {
        public bool? UseCache { get; set; }
        public string? ExpireTimeInMinute { get; set; }

        public static CacheConfiguration Create(DispatcherMessage dispatcherMessage)
        {
            bool? useCache = null;
            if (int.TryParse(dispatcherMessage.GetConfig("Ex-IranianRanking-Gate-UseCache"), out int intUseCache))
                useCache = intUseCache == 1;

            return new CacheConfiguration
            {
                UseCache = useCache,
                ExpireTimeInMinute = dispatcherMessage.GetConfig("Ex-IranianRanking-Gate-ExpireTimeInMinute")
            };
        }
    }
}