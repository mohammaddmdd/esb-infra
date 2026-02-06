using System.Linq;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Helpers
{
    public static class CommonHelper
    {
        public static ErrorItemWithValue GenerateError(int rsCode, string propertyName, object value = null, string paramPath = null, string message = null)
        {
            return new ErrorItemWithValue
            {
                Code = rsCode,
                Desc = message,
                ParamName = propertyName,
                ParamPath = paramPath == null ? propertyName : paramPath,
                Values = value == null ? null : new List<object> { value }
            };
        }

        public static void CheckNullString(Dictionary<string, string> dictionary, string propertyName, string propertyValue)
        {
            if (!string.IsNullOrEmpty(propertyValue))
            {
                dictionary.Add(propertyName, propertyValue);
            }
        }

        public static void CheckNullString(Dictionary<string, string> dictionary, string property, string[] propertyValue)
        {
            if (propertyValue != null && propertyValue.Any())
            {
                dictionary.Add($"{property}", string.Join($"&{property}=", propertyValue));
            }
        }
    }
}
