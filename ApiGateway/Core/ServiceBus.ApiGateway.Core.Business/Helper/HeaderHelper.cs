using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace ServiceBus.ApiGateway.Core.Business.Helper
{
    public static class HeaderHelper
    {
        public static (bool IsSuccess, Dictionary<string, List<object>> Result) GetHeaderValuesByKeys(Dictionary<string,string[]> headers, List<string> keys)
        {
            try
            {
                var headerDic = new Dictionary<string, List<object>>();

                foreach (var key in keys)
                    if (headers.TryGetValue(key, out var values))
                        headerDic.Add(key, new List<object>(values));

                return (true,headerDic);
            }
            catch (Exception ex)
            {
               StaticLogger.Logger.Error(ex,$"{ex.Message} GetHeaderValuesByKeys");
            }

            return (false, null);
        }

        public static void Add(DispatcherMessage dispatcherMessage, string v, object value)
        {
            throw new NotImplementedException();
        }
    }
}
