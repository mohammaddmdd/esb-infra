using System;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Shaparak.PayaTransferInquiry.Start.Shared;

namespace Mediator.Shaparak.PayaTransferInquiry.Start.Helpers
{
    public static class CommonHelper
    {
        public static T JsonDeserializeCheckDuplicate<T>(this string jsonString, List<ErrorItemWithValue> errorList, ILogger logger)
        {
            var result = default(T);
            try
            {
                JToken.Parse(jsonString.ToLower(), new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
                result = jsonString.JsonDeserialize<T>();
            }
            catch (JsonReaderException e)
            {
                if (errorList == null)
                    errorList = new List<ErrorItemWithValue>();

                var obj = JObject.Parse(jsonString, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Ignore });

                var prop = obj.Properties().Last(w => w.Name.Equals(e.Path, StringComparison.OrdinalIgnoreCase));

                var rgx = new Regex($"{prop.Name}");
                jsonString = rgx.Replace(jsonString, $"###***_{Guid.NewGuid()}", 1);

                errorList.Add(new ErrorItemWithValue
                {
                    ParamName = prop.Name,
                    Code = (int)RsCodeType.DuplicateRecord,
                    Desc = "ورودی درخواست دارای پارامتر تکراری می باشد",
                    ParamPath = prop.Path,
                    Values = new List<object>() { prop.Value.Type == JTokenType.Null ? "null" : prop.Value.ToSafeString()?.Replace("\r", "")?.Replace("\n", "") }
                });

                result = jsonString.JsonDeserializeCheckDuplicate<T>(errorList, logger);
            }
            catch (Exception e)
            {
                logger.LogError(e.Message, e);
            }
            return result;
        }

        public static DateTime? TimeStampToLocalTime(this string date)
        {
            return new DateTime(1970, 1, 1).AddMilliseconds(double.Parse(date)).ToLocalTime();
        }

        public static long GetTotalMillisecondTransactionDate(DateTime transactionDate)
        {
            var sourceDate = new DateTime(1970, 1, 1);
            var span = transactionDate - sourceDate;
            var longTransactionDate = (long)span.TotalMilliseconds;
            return longTransactionDate;
        }
    }
}
