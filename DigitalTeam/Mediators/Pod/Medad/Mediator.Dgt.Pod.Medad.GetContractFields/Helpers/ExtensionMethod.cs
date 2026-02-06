using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Dgt.Pod.Medad.GetContractFields.Helpers
{
    public static class ExtensionMethod
    {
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
    }
}
