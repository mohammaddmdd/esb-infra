using Mediator.Cms.BlockCardWithCardNumber.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Cms.BlockCardWithCardNumber.Helpers
{
    internal class Validator
    {
        public static CauseEnum ValidateCauseEnum(InputRequestModel request)
        {
            if (string.IsNullOrEmpty(request.Cause))
                request.Cause = CauseEnum.Others.ToString();

            CauseEnum cause = CauseEnum.Others;
            if (!Enum.TryParse(request.Cause, out cause))
                throw new MediatorException("Invalid enum", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "Cause" } });

            return cause;
        }
    }
}
