using System;
using System.Collections.Generic;
using Mediator.In.Hamyari.GetAllRealCustomerRequests.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.Hamyari.GetAllRealCustomerRequests.Common
{
    public class Helpers
    {
        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            if (String.IsNullOrEmpty(inputRequestModel.CustomerNumber) && String.IsNullOrEmpty(inputRequestModel.NationalCode)) 
            {
                throw new MediatorException("Invalid input", 1038,
                    new List<ErrorItem>
                    {
                        new ErrorItem { Code = 3064, Desc = "", ParamName = "CustomerNumber" },
                        new ErrorItem { Code = 3064, Desc = "", ParamName = "NationalCode" }
                    });
            }
        }
    }
}
