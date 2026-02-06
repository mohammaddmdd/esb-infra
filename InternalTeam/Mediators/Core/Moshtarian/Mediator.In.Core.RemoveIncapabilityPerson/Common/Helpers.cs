using Mediator.In.Core.RemoveIncapabilityPerson.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.RemoveIncapabilityPerson.Common
{
    public class Helpers
    {
        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            List<ErrorItem> errorItems = new List<ErrorItem>();
            if (string.IsNullOrEmpty(inputRequestModel.CustomerNumber)
                && string.IsNullOrEmpty(inputRequestModel.NationalCode))
            {
                errorItems.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "CustomerNumber" });
                errorItems.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "NationalCode" });
            }
            if (errorItems.Any())
                throw new MediatorException("Invalid input", 1038, errorItems);
        }
    }
}
