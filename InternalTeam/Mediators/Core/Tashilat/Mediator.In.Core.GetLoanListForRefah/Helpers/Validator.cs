using Mediator.In.Core.GetLoanListForRefah.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetLoanListForRefah.Helpers
{
    public class Validator
    {
        public static void RequestValidate(InputRequestModel inputRequestModel)
        {
            var errorItems = new List<ErrorItem>();
            if (string.IsNullOrEmpty(inputRequestModel.FileNumber) && string.IsNullOrEmpty(inputRequestModel.CustomerNumber))
            {
                errorItems.Add(new ErrorItem { Code = 3064, ParamName = "FileNumber", ParamPath = "FileNumber" });
                errorItems.Add(new ErrorItem { Code = 3064, ParamName = "CustomerNumber", ParamPath = "CustomerNumber" });
            }


            if (errorItems.Any())
            {
                throw new MediatorException("Invalid request.", 1038, errorItems);
            }
        }
    }
}