using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;

namespace Mediator.In.SSO.BankSign.Models
{
    public class OutputRequestModel
    {
        public static void SetEndPoint(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {
            var cmsMode = dispatcherMessage.ApiOptions["ESB-IN-CmsMode"];
            var hashAlgorithm = dispatcherMessage.ApiOptions["ESB-IN-HashAlgorithm"];
            dispatcherMessage.EndPointModel.EndPointUri += $@"/{cmsMode}/{hashAlgorithm}";
        }

        public static byte[] Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest, string clientId)
        {
            var dataToBeDisplayed = dispatcherMessage.ApiOptions["DataToBeDisplayed"];
            var outputDic = new Dictionary<string, object>
            {
                { "guid" , $"{clientId}-{DateTime.Now:yyyyMMddHHmmss}04-{inputRequest.DemandIdentifier}"},
                { "request_id" , inputRequest.DemandIdentifier },
                { "client_id" , clientId },
                { "request_type", "04" },
                { "data_to_be_signed", inputRequest.DataToBeSigned },
                { "data_to_be_displayed", dataToBeDisplayed },
            };

            return outputDic.ToJson().ConvertToBytes();
        }
    }
}
