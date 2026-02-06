using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Mediators.Cbi.Mana.CardInquiry.Models;

namespace Test.Unit.Mediators.Cbi.Mana.CardInquiry.Builders.ResponseModelBuilder
{
    public class ErrorItemBuilder
    {
        public static async Task<ErrorItemWithValue> ConvertToErrorItem(IRequestManager requestManager, DispatcherMessage dispatcherMessage, Dictionary<string, string> props, ErrorTest error)
        {
            Message errorMessage = new Message();
            var isNahab = false;
            var nahabInvalidCodes = dispatcherMessage.StaticValues["Ex-CardInquiry-NahabInvalidCodes"].Split(",").ToList();
            if (nahabInvalidCodes != null && nahabInvalidCodes.Any() && nahabInvalidCodes.Any(x => string.Equals(x, error.Code, StringComparison.OrdinalIgnoreCase)))
            {
                isNahab = true;
                errorMessage = await requestManager.GetThirdPartyResultMessages("CbiNahab", error.Values.FirstOrDefault().ToString());
            }
            else
                errorMessage = await requestManager.GetThirdPartyResultMessages("CbiMana", error.Code);

            var param = !string.IsNullOrWhiteSpace(error.Param) ? (props.FirstOrDefault(p => p.Key.IndexOf(error.Param, StringComparison.OrdinalIgnoreCase) >= 0).Value ?? error.Param) : null;

            return new ErrorItemWithValue()
            {
                Code = errorMessage.RsCode,
                Desc = errorMessage.FaMessage,
                ParamName = param,
                ParamPath = param,
                Values = error.Values != null && error.Values.Any() && !isNahab ? error.Values : null
            };
        }
    }
}
