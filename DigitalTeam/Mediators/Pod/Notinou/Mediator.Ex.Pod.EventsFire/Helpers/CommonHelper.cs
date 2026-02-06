using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Pod.EventsFire.Helpers
{
    public static class CommonHelper
    {
        //public static bool CheckIsNull(List<string> obj)
        //{
        //    return obj == null || !obj.Any();
        //}

        //public static bool CheckIsNull(string obj)
        //{
        //    return string.IsNullOrWhiteSpace(obj);
        //}

        //public static bool CheckIsNull(Dictionary<string,string> obj)
        //{
        //    return obj == null || !obj.Any();
        //}

        //public static List<string> CalcNullObject(List<string> obj)
        //{
        //    return CheckIsNull(obj) ? null : obj;
        //}

        //public static string CalcNullObject(string obj)
        //{
        //    return CheckIsNull(obj) ? null : obj;
        //}

        //public static Dictionary<string, string> CalcNullObject(Dictionary<string, string> obj)
        //{
        //    return CheckIsNull(obj) ? null : obj;
        //}

        public static string ToCustomJsonWithIgnoreNull(this object obj, ILogger logger)
        {
            var result = string.Empty;

            try
            {
                result = JsonConvert.SerializeObject(obj, Formatting.Indented, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"ToCustomJsonWithIgnoreNull-{ex.Message}");
            }

            return result;
        }

        //public static void ValidateDictionary(this Dictionary<string, string> items, List<ErrorItem> errorList, bool isRequired, string path, string paramName = null, int errorCode = 1038)
        //{
        //    if (isRequired || (items != null && items.Any()))
        //        if (!items.Any() || items.Any(a => string.IsNullOrWhiteSpace(a.Key) || a.Key == null || a.Key == string.Empty))
        //            errorList.Add(ExceptionHelper.GenerateError(errorCode, paramName ?? path, items, path));
        //}
    }
}
