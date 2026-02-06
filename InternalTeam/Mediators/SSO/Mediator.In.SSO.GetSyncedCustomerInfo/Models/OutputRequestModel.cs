using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.SSO.GetSyncedCustomerInfo.Models
{
    public class OutputRequestModel
    {
        public static Dictionary<string, string> GenerateQueryStringRequest(DispatcherMessage dispatcherMessage, InputRequestModel requestModel)
        {
            Dictionary<string, string> requestDictionery = new Dictionary<string, string>();
            
            if (!string.IsNullOrEmpty(requestModel.CustomerNumber))
                requestDictionery.Add("userCode", requestModel.CustomerNumber);
            
            if (requestModel.AccountType != null && requestModel.AccountType.Any())
                requestDictionery.Add("accountType", string.Join("%2C", requestModel.AccountType));
            
            if (!string.IsNullOrEmpty(requestModel.NationalCode))
                requestDictionery.Add("nationalCode", requestModel.NationalCode);
            
            return requestDictionery;
        }
    }
}
