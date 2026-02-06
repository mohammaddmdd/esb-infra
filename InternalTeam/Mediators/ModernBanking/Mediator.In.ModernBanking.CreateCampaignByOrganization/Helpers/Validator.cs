using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.In.ModernBanking.CreateCampaignByOrganization.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.CreateCampaignByOrganization.Helpers
{
    public class Validator
    {
        public static void ValidateToken(IDispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.Where(x => x.Key.Contains("AccessToken", System.StringComparison.OrdinalIgnoreCase)).AnyNotNull())
            {
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, ParamName = "AccessToken", ParamPath = "Header" } });
            }
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders.Where(x => x.Key.Contains("AccessToken", System.StringComparison.OrdinalIgnoreCase)).FirstOrDefault().Value.FirstOrDefault() };
        }

        public static void ValidateLimitation(DispatcherMessage dispatcherMessage, InputRequestModel requestModel)
        {
            if (requestModel.Limitations != null && requestModel.Limitations.Any())
            {
                var errorListItem = new List<ErrorItem>();
                for (int i = 0; i < requestModel.Limitations.Count; i++)
                {
                    if (string.IsNullOrEmpty(requestModel.Limitations[i]?.ActionType))
                        errorListItem.Add(new ErrorItem { Code = 3064, ParamName = "ActionType", ParamPath = "Limitations[" + i + "]" + ".ActionType" });

                    if (string.IsNullOrEmpty(requestModel.Limitations[i]?.ValueType))
                        errorListItem.Add(new ErrorItem { Code = 3064, ParamName = "ValueType", ParamPath = "Limitations[" + i + "]" + ".ValueType" });

                    if (string.IsNullOrEmpty(requestModel.Limitations[i]?.PeriodType))
                        errorListItem.Add(new ErrorItem { Code = 3064, ParamName = "PeriodType", ParamPath = "Limitations[" + i + "]" + ".PeriodType" });
                }

                if (errorListItem.Count > 0)
                    throw new MediatorException("Invalid input", 1038, errorListItem);
            }
        }
    }
}