
using Mediator.In.Core.GroupPaymentInquiryFromCore.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.In.Core.GroupPaymentInquiryFromCore.Common
{
    public static class Helper
    {
        public static long? DecimalToLong(this decimal? value)
        {
            if (value == null) return null;
            return decimal.ToInt64((decimal)value);
        }

        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            if(!string.IsNullOrEmpty( inputRequestModel.FirstIndex) && string.IsNullOrEmpty(inputRequestModel.LastIndex))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "LastIndex" } });
           
            if (string.IsNullOrEmpty(inputRequestModel.FirstIndex) && !string.IsNullOrEmpty(inputRequestModel.LastIndex))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, Desc = "", ParamName = "FirstIndex" } });

        }
    }
}
