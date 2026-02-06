using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Linq;

namespace Mediator.In.Charging.ChargeInfo.Models
{
    public class OutputRequestModel
    {
        public static byte[] Create(InputRequestModel inputRequestModel,DispatcherMessage dispatcherMessage , ILogger logger)
        {
            string sender;
            if (!dispatcherMessage.StaticValues.Any(x => x.Key == "BillChargeSender"))
            {
                logger.LogWarning("BillChargeSenderNotSet.UseCIFNickName");
                sender = dispatcherMessage.Client.CIFNickname;
            }
            else
                sender = dispatcherMessage.StaticValues["BillChargeSender"];

            if (string.IsNullOrWhiteSpace(sender) || sender.Length != 6)
                throw new MediatorException("Sender is not correctly setted in client.CIFNickname", 1015);

            
                var guid = DateTime.Now.ToString("yyyyMMddHHmmss") + Guid.NewGuid().ToString().Replace("-", "");

            var billToken = dispatcherMessage.GetExtraValue<string>("BillChargeToken");
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { billToken });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new string[] { billToken };
            
            return new 
            {
                Guid = dispatcherMessage.ApiOptions["In-BillCharge-BillChargeUsername"] + guid,
                Sender = sender,
                ProductId = 2,
                OperatorCode = inputRequestModel.OperatorCode,
                OperatorId = inputRequestModel.OperatorId

            }.ToJson().ConvertToBytes();

        }
    }
}
