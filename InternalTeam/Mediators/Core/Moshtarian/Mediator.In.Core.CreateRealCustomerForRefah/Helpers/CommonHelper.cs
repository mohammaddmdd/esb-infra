using Mediator.In.Core.CreateRealCustomerForRefah.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.CreateRealCustomerForRefah.Helpers
{
    internal class CommonHelper
    {
        public static void RequestValidate(InputRequestModel inputRequestModel)
        {
            var errorItems = new List<ErrorItem>();
            if (string.IsNullOrEmpty(inputRequestModel.CustomerNumber) && string.IsNullOrEmpty(inputRequestModel.NationalCode))
            {
                errorItems.Add(new ErrorItem { Code = 3064, ParamName = "CustomerNumber", ParamPath = "CustomerNumber" });
                errorItems.Add(new ErrorItem { Code = 3064, ParamName = "NationalCode", ParamPath = "NationalCode" });

            }


            if (errorItems.Any())
            {
                throw new MediatorException("Invalid request.", 1038, errorItems);
            }
        }
    }
}
