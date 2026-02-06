using Mediator.In.Core.GetUserCeilingAmount.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GetUserCeilingAmount.Helpers
{
    public class Validator
    {
        public static void ValidateInput(InputRequestModel inputRequest)
        {
            var errorList = new List<ErrorItem>();
            if (string.IsNullOrEmpty(inputRequest.PersonnelCode) && string.IsNullOrEmpty(inputRequest.BranchCode))
            {
                errorList.Add(new ErrorItem { Code = 1038, ParamName = "BranchCode", ParamPath = "BranchCode" });
                errorList.Add(new ErrorItem { Code = 1038, ParamName = "PersonnelCode", ParamPath = "PersonnelCode" });
            }
            if(errorList.Any())
                throw new MediatorException("Invalid RequestDetails", 1038, errorList);
        }
    }
}


