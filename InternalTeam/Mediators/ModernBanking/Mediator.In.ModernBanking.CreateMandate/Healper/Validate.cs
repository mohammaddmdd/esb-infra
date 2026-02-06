using Mediator.In.ModernBanking.CreateMandate.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.CreateMandate.Healper
{
    public class Validator
    {
        public static void ValidateToken(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("AccessToken"))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["AccessToken"].GetValue(0).ToString() };
        }
        public static void ValidateLimitation(DispatcherMessage dispatcherMessage, InputRequestModel requestModel)
        {
            if (requestModel.Limitations != null && requestModel.Limitations.Any())
            {
                var errorListItem = new List<ErrorItem>();
                for (int i = 0; i < requestModel.Limitations.Count; i++)
                {
                    if (string.IsNullOrEmpty(requestModel.Limitations[i].ActionType.ToString()))
                        errorListItem.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "ActionType", ParamPath = "Limitations[" + i + "]" + ".ActionType" });

                    if (string.IsNullOrEmpty(requestModel.Limitations[i].ValueType.ToString()))
                        errorListItem.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "ValueType", ParamPath = "Limitations[" + i + "]" + ".ValueType" });
                
                    if (string.IsNullOrEmpty(requestModel.Limitations[i].PeriodType.ToString()))
                        errorListItem.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "PeriodType", ParamPath = "Limitations[" + i + "]" + ".PeriodType" });
                }

                if (errorListItem.Count > 0)
                    throw new MediatorException("Invalid input", 1038, errorListItem);
            }
        }
    }
}
