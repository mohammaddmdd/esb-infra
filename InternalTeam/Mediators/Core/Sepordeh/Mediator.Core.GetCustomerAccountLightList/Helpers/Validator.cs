using Mediator.Core.GetCustomerAccountLightList.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;

namespace Mediator.Core.GetCustomerAccountLightList.Helpers
{
    public static class Validator
    {
        public static void InputValidation(InputRequestModel inputRequestModel)
        {
            if (string.IsNullOrEmpty(inputRequestModel.CustomerId) && string.IsNullOrEmpty(inputRequestModel.NationalId))
            {
                throw new MediatorException("Invalid Data Format", 1038, new List<ErrorItem>
                {
                    new ErrorItem {Code = 1038, Desc = "", ParamName = "CustomerId"},
                    new ErrorItem {Code = 1038, Desc = "", ParamName = "NationalId"},
                });
            }
        }
        public static string GetRelationTypeList(this List<string> values)
        {
            if (values != null)
            {
                return string.Join("#", values);
            }
            return "";
        }
    }
}
