using Mediator.In.Core.AddRealCustomerToBlackList.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.AddRealCustomerToBlackList.Common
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

        public static string GetReason(this List<string> values)
        {
            if(values != null)
            {
                return string.Join("#", values);
            }
            return "";
        }
    }
}
