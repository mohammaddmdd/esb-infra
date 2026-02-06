using Mediator.Core.GetLoanList.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Core.GetLoanList.Helpers
{
    public class Validator
    {
        public static void RequestValidate(InputRequestModel inputRequestModel)
        {
            var errorItems = new List<ErrorItem>();
            if (string.IsNullOrEmpty(inputRequestModel.FileNumber) && inputRequestModel.CustomerNumber == 0)
            {
                errorItems.Add(new ErrorItem { Code = 1038, ParamName = "FileNumber", ParamPath = "FileNumber" });
                errorItems.Add(new ErrorItem { Code = 1038, ParamName = "CustomerNumber", ParamPath = "CustomerNumber" });
            }

            if (!string.IsNullOrEmpty(inputRequestModel.StatusCode) && (!Enum.IsDefined(typeof(StatusCode), inputRequestModel.StatusCode)))
            {
                errorItems.Add(new ErrorItem { Code = 1038, ParamName = "StatusCode", ParamPath = "StatusCode" });
            }

            if (errorItems.Any())
            {
                throw new MediatorException("Invalid request.", 1038, errorItems);
            }
        }
    }
}