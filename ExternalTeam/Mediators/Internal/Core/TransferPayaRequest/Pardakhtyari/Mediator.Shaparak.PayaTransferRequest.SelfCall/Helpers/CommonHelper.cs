using System;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Shaparak.PayaTransferRequest.SelfCall.Helpers
{
    public static class CommonHelper
    {
        public static T JsonDeserializeCheckDuplicate<T>(this string jsonString, List<ErrorItemWithValue> errorList, ILogger logger)
        {
            var result = default(T);
            try
            {
                JsonLoadSettings settings = new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error };

                JToken.Parse(jsonString.ToLower(), settings);
                result = jsonString.JsonDeserialize<T>();
            }
            catch (JsonReaderException e)
            {
                if (errorList == null)
                    errorList = new List<ErrorItemWithValue>();

                var obj = JToken.Parse(jsonString, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Ignore });
                var index = e.Path.SplitString(".").FirstOrDefault().Trim('[', ']').ToSafeInt();
                var path = e.Path.SplitString(".").LastOrDefault();
                var prop = ((JObject)obj[index]).Properties().Last(w => w.Name.Equals(path, StringComparison.OrdinalIgnoreCase));

                var rgx = new Regex($"{prop.Name}");
                jsonString = rgx.Replace(jsonString, $"###***_{Guid.NewGuid()}", 1);

                if (!errorList.Any(e => string.Equals(e.ParamPath, prop.Path, StringComparison.OrdinalIgnoreCase)))
                {
                    errorList.Add(new ErrorItemWithValue
                    {
                        ParamName = prop.Name,
                        Code = 1733,
                        Desc = "ورودی درخواست دارای پارامتر تکراری می باشد",
                        ParamPath = prop.Path,
                        Values = new List<object>() { prop.Value.Type == JTokenType.Null ? "null" : prop.Value.ToSafeString()?.Replace("\r", "")?.Replace("\n", "") }
                    });
                }

                result = jsonString.JsonDeserializeCheckDuplicate<T>(errorList, logger);
            }
            catch (Exception e)
            {
                logger.LogError(e.Message, e);
            }
            return result;
        }

        public static T CustomJsonDeserialize<T>(this string jsonString)
        {
            JToken.Parse(jsonString.ToLower(), new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Ignore });
            return jsonString.JsonDeserialize<T>();
        }        
    }
}
