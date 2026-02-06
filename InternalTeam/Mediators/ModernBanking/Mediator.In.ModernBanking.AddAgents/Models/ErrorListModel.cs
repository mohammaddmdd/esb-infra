using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.AddAgents.Models
{
    public class ErrorListModel
    {
        public static List<ErrorItem> Create(FailedResponseModel failedResponseModel)
        {
            if (failedResponseModel == null || failedResponseModel.Errors == null || !failedResponseModel.Errors.Any())
            {
                return null;
            }

            var errorItems = new List<ErrorItem>();
            foreach (var error in failedResponseModel.Errors)
            {
                if (error.Value.Any())
                {
                    foreach (var value in error.Value)
                    {
                        var errorItem = new ErrorItem { Desc = value, Code = 1038, ParamName = error.Key, ParamPath = error.Key };
                        errorItems.Add(errorItem);
                    }
                }
            }
            return errorItems;
        }
    }
}
