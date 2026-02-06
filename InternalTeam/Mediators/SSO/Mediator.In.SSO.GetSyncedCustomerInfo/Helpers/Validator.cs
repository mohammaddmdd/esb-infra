using Mediator.In.SSO.GetSyncedCustomerInfo.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.SSO.GetSyncedCustomerInfo.Helpers
{
    public class Validator
    {
        public static void GetAuthorization(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
                throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 3064, Desc = "", ParamName = "AccessToken", ParamPath = "Header" } });
            else

            {
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { dispatcherMessage.RequestHeaders["accessToken"].FirstOrDefault().ToString() };
                dispatcherMessage.RequestHeaders.Remove("accessToken");
            }
        }

        public static void InputRequestValidation(InputRequestModel inputRequestModel)
        {
            if (string.IsNullOrEmpty(inputRequestModel.CustomerNumber) && string.IsNullOrEmpty(inputRequestModel.NationalCode))
            {
                List<ErrorItem> errorItems = new List<ErrorItem>();
                errorItems.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "NationalCode", ParamPath = "NationalCode" });
                errorItems.Add(new ErrorItem { Code = 1038, Desc = "", ParamName = "CustomerNumber", ParamPath = "CustomerNumber" });
                throw new MediatorException("Invalid input", 1038, errorItems);
            }
        }
    }
}