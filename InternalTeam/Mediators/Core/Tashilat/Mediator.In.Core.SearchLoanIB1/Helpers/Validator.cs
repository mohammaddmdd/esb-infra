using Mediator.In.Core.SearchLoanIB1.Models;
using Mediator.In.Core.SearchLoanIB1.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;


namespace Mediator.In.Core.SearchLoanIB1.Helpers
{
    public class Validator
    {
        public static void InputValidation(InputRequestModel inputRequestModel)
        {
            if (string.IsNullOrEmpty(inputRequestModel.CustomerNumber) && string.IsNullOrEmpty(inputRequestModel.FileNumber))
            {
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "CustomerNumber", ParamName = "CustomerNumber" }, { new ErrorItem { Code = 1038, Desc = "FileNumber", ParamName = "FileNumber" } } });
            }
        }
    }
}