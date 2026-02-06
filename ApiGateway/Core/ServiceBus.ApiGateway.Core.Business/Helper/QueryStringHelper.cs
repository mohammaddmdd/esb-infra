using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ServiceBus.ApiGateway.Core.Business.Helper
{
    public static class QueryStringHelper
    {
        public static (bool IsSuccess, Dictionary<string, List<object>> Result) GetQueryStringValuesByKeys(Uri uri, List<string> keys)
        {
            try
            {
                var queryStringDic = new Dictionary<string, List<object>>();

                foreach (var key in keys)
                {
                    var values = HttpUtility.ParseQueryString(uri.Query).GetValues(key);
                    if (values != null && values.Any())
                        queryStringDic.Add(key, new List<object>(values));
                }

                return (true, queryStringDic);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"{ex.Message} GetQueryStringValuesByKeys");
            }

            return (false, null);
        }
    }
}
