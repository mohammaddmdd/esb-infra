using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;

namespace Mediator.In.ModernBanking.CreateAttorneyDepositCustomer.Models
{
    internal class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel requestModel)
        {

            var RequestBody = new Dictionary<string, object>
                {
                   { "planUniqueNumber",requestModel.PlanUniqueNumber},
                   { "depositNumber",requestModel.DepositNumber}
                };
            if (!string.IsNullOrWhiteSpace(requestModel.BrokerPermission))
                RequestBody.Add("brokerPermission", requestModel.BrokerPermission.ToSafeInt());

            if (!string.IsNullOrWhiteSpace(requestModel.BrokerTransferAmount))
                RequestBody.Add("brokerTransferAmount", requestModel.BrokerTransferAmount);


            return RequestBody.ToJson().ConvertToBytes();
        }
    }
}
