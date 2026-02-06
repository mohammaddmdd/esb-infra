using Mediator.Cms.IssuePin.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;

namespace Mediator.Cms.IssuePin.Helpers
{
    internal class Validator
    {
        public static void InputValidation(InputRequestModel inputRequestModel)
        {
            if (!Enum.IsDefined(typeof(PinTypeEnum), inputRequestModel.PinType))
            {
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = nameof(inputRequestModel.PinType) } });
            }
        }
    }
}
