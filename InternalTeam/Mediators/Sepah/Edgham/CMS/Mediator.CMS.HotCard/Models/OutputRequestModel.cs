using Apache.NMS;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.CMS.HotCard.Models
{
    public class HotCardFromBranchOutputRequestModel
    {
        
        [JsonProperty("cardPAN")]
        public string CardPAN { get; set; }
        [JsonProperty("cause")]
        public int Cause { get; set; }
        [JsonProperty("feePayType")]
        public int FeePayType { get; set; }
        [JsonProperty("clientType")]
        public string ClientType { get; set; }
        [JsonProperty("payFeeAccountNumber")]
        public string PayFeeAccountNumber { get; set; }
        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }
        public async static Task< HotCardFromBranchOutputRequestModel> CreateRequestModelContent(InputRequestModel inputRequest,IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            int causeToCms = 0;

            if (inputRequest.Cause == "0") causeToCms = 1;//do-->Hot  :D -- مسدودی
            else if (inputRequest.Cause == "2") causeToCms = 5;//do-->Warm :D -- مفقودی

            return new HotCardFromBranchOutputRequestModel
            {
                CardPAN = inputRequest.CardPan,
                Cause = causeToCms,
                FeePayType = inputRequest.FeePayType.ToSafeInt(),
                ClientType = inputRequest.ClientType,
                PayFeeAccountNumber = inputRequest.PayFeeAccountNumber,
                TransactionId = !string.IsNullOrEmpty(inputRequest.TransactionId)? inputRequest.TransactionId: await requestManager.GenerateNewTid(dispatcherMessage.Client, true)
            };
        }
        public static ExternalQueueRequestModel CreateRequestModelForQueue(DispatcherMessage dispatcherMessage, HotCardFromBranchOutputRequestModel content)
        {
            return ExternalQueueRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: dispatcherMessage.ApiOptions["ESB-CMS-QueueConnectionName"],
                connectionUriString: dispatcherMessage.GetEndPoint(),
                content: content.ToSafeJson(),
                writeQueue: "hotcardIn",
                readQueue: "hotcardOut",
                isAsync: false,
                requestTimeout: dispatcherMessage.GetRequestTimeout(),
                consumerListenerIsActive: true,
                readWriteMode: QueueRequestReadWrite.TextMessage,
                acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                username: dispatcherMessage.ApiOptions["ESB-CMS-QueueUsername"],
                password: dispatcherMessage.ApiOptions["ESB-CMS-QueuePassword"],
                extraData: null,
                priority: MsgPriority.VeryHigh,
                sendNmsReplyTo: false);
        }
    }

    public class EnableCardFromBranchOutputRequestModel
    {
        [JsonProperty("cardPAN")]
        public string CardPAN { get; set; }

        public static EnableCardFromBranchOutputRequestModel CreateRequestModelContent(InputRequestModel inputRequest)
        {
            return new EnableCardFromBranchOutputRequestModel
            {
                CardPAN = inputRequest.CardPan,
            };
        }

        public static ExternalQueueRequestModel CreateRequestModelForQueue(DispatcherMessage dispatcherMessage, EnableCardFromBranchOutputRequestModel content)
        {
            return ExternalQueueRequestModel.Create(
                requestId: dispatcherMessage.RequestId,
                connectionName: dispatcherMessage.ApiOptions["ESB-CMS-QueueConnectionName"],
                connectionUriString: dispatcherMessage.GetEndPoint(),
                content: content.ToSafeJson(),
                writeQueue: "cardIn",
                readQueue: "cardOut",
                isAsync: false,
                requestTimeout: dispatcherMessage.GetRequestTimeout(),
                consumerListenerIsActive: true,
                readWriteMode: QueueRequestReadWrite.TextMessage,
                acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                username: dispatcherMessage.ApiOptions["ESB-CMS-QueueUsername"],
                password: dispatcherMessage.ApiOptions["ESB-CMS-QueuePassword"],
                extraData: null,
                priority: MsgPriority.VeryHigh,
                sendNmsReplyTo: false);
        }

        public static void CreateQueryStringRequest(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            dispatcherMessage.EndPointModel.QueryStrings.Add("cardPAN", inputRequestModel.CardPan);
            dispatcherMessage.EndPointModel.QueryStrings.Add("serviceName", "enableCardFromBranch");
            dispatcherMessage.EndPointModel.QueryStrings.Add("userName", dispatcherMessage.ApiOptions["CMSHttpUsername"]);
            dispatcherMessage.EndPointModel.QueryStrings.Add("password", dispatcherMessage.ApiOptions["CMSHttpPassword"]);
            dispatcherMessage.EndPointModel.EndPointUri = dispatcherMessage.ApiOptions["CmsUrl"];
        }
    }
}
