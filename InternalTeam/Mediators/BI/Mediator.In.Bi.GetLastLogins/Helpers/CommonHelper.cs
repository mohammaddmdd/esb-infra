using Mediator.In.Bi.GetLastLogins.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Bi.GetLastLogins.Helpers
{
    internal class CommonHelper
    { 
        public static void ValidateRequestModel(InputRequestModel requestItem)
        {
            if (string.IsNullOrEmpty(requestItem.CustomerNumber) && string.IsNullOrEmpty(requestItem.UserName))
            {
                throw new MediatorException("Invalid input", 1038,
                    new List<ErrorItem>
                        { new ErrorItem { Code = 2941, Desc = string.Empty, ParamName = "CustomerNumber", ParamPath = "CustomerNumber" },
                        { new ErrorItem { Code = 2941, Desc = string.Empty, ParamName = "UserName", ParamPath = "UserName" } } 
                    });
            }
        }
    }
}
