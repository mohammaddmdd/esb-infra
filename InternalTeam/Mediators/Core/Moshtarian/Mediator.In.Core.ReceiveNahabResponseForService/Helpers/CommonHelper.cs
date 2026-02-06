using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using Mediator.In.Core.ReceiveNahabResponseForService.Models;

namespace Mediator.In.Core.ReceiveNahabResponseForService.Helper
{
    public class CommonHelper
    {
        public static void ValidateRequest(InputRequestModel requestModel)
        {
            if (string.IsNullOrEmpty(requestModel.CustomerNumber) && string.IsNullOrEmpty(requestModel.Date))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, ParamName = "CustomerNumber" }, new ErrorItem { Code = 2941, ParamName = "Date" } });
        }
    }
}
