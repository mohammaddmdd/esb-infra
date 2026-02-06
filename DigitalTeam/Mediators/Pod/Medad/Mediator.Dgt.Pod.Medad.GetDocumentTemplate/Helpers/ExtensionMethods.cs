using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Dgt.Pod.Medad.GetDocumentTemplate.Helpers
{
    public static class ExtensionMethods
    {
        public static bool IsExceded(this int? size, int maxSize) => size > maxSize;

        public static string CreateErrorMessage(this List<string> message)
        {
            StringBuilder result = new StringBuilder();

            if (message?.Count() == 1)
                result = result.Append(message.FirstOrDefault().ToSafeString());
            else
            {
                int index = 1;
                message?.ForEach(x => result.Append(string.Concat(index++, "- ", x.ToSafeString(), Environment.NewLine)));
            }

            return result.ToSafeString();
        }

        public static bool TryParseBooleanWithTrueAsDefault(this string data)
        {
            Boolean parsedValue = true;

            if (data.ToSafeString().ToLower() == "false")
                parsedValue = false;

            return parsedValue;
        }
    }
}