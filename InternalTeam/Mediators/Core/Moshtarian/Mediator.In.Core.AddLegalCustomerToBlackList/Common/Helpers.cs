using Mediator.In.Core.AddLegalCustomerToBlackList.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.AddLegalCustomerToBlackList.Common
{
    public static class Helpers
    {
        public static string ConvertToJson(this object value)
        {
            return value.ToJson().Replace("\"", "\'");
        }
        public static void ValidateRequest(InputRequestModel inputRequestModel)
        {
            if (!inputRequestModel.Restriction.Any())
            {
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "Restriction" } });
            }
            if (!inputRequestModel.EntryMails.Any())
            {
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "EntryMails" } });
            }
        }
    }
}
