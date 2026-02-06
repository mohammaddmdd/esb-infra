using Mediator.In.Charging.ChargeInfo.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Charging.ChargeInfo.Helper
{
    public class CommonHelper
    {
        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            if(string.IsNullOrWhiteSpace( inputRequestModel.OperatorCode) && string.IsNullOrWhiteSpace(inputRequestModel.OperatorId))
                throw new MediatorException("Invalid input", 4400);

        }
    }
}
