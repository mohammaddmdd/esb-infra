using Mediator.Dgt.Pod.CorePlatform.PayFacility.Helpers;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Dgt.Pod.CorePlatform.PayFacility.Models
{
    public class OutputRequest
    {
        public static void Create(InputRequest inputRequest, string requestTransactionId, string bankAccount, string type,DispatcherMessage dispatcherMessage, string extraInfo)
        {

            dispatcherMessage.EndPointModel.QueryStrings.TryAdd("uniqueId", requestTransactionId); 
            dispatcherMessage.EndPointModel.QueryStrings.TryAdd("bankAccount", bankAccount); 
            dispatcherMessage.EndPointModel.QueryStrings.TryAdd("type", type); 
            dispatcherMessage.EndPointModel.QueryStrings.TryAdd("amount", inputRequest.Amount.ToString());

            if (!string.IsNullOrEmpty(inputRequest.SourceDepositNumber))
            dispatcherMessage.EndPointModel.QueryStrings.TryAdd("sourceDepositNumber", inputRequest.SourceDepositNumber);
            else
            dispatcherMessage.EndPointModel.QueryStrings.TryAdd("sourceUserId", inputRequest.UserId);

            if (!string.IsNullOrEmpty(inputRequest.ExtraInfo))
                dispatcherMessage.EndPointModel.QueryStrings.TryAdd("extraInfo", extraInfo);

            if (!string.IsNullOrEmpty(inputRequest.Description))
                dispatcherMessage.EndPointModel.QueryStrings.TryAdd("description", inputRequest.Description);

        }
    }
}