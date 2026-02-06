using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.DirectoryServices.Protocols;

namespace Mediator.In.Cms.AddCardServiceItem.Models
{
    public class OutputRequestModel
    {
        public string transactionId { get; set; }
        public string cardPAN { get; set; }
        public int cardServiceValueObject_type { get; set; }
        public string cardServiceValueObject_filterList1 { get; set; }
        public string cardServiceValueObject_filterList2 { get; set; }
        public string cardServiceValueObject_filterList4 { get; set; }     
        public string cardServiceValueObject_currency { get; set; }
        public int cardServiceValueObject_cycle { get; set; }
        public bool cardServiceValueObject_applyTransactionFilter { get; set; }
        public string cardServiceValueObject_amountOrCount { get; set; }
        public string cardServiceValueObject_valueOfOnUs { get; set; }
        public int cardServiceValueObject_cycleCount { get; set; }
        public string feePayType { get; set; }
        public string feeDepositNumber { get; set; }
        public string deviceIP { get; set; }
        public string terminalId { get; set; }
        public string terminalTypeCode { get; set; }
        public static void Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["ESB-CMS-QueueUsername"];
            var password = dispatcherMessage.ApiOptions["ESB-CMS-QueuePassword"];
            var connectionName = dispatcherMessage.ApiOptions["ESB-CMS-QueueConnectionName"];
            var content = new OutputRequestModel() 
            {
                transactionId = inputRequestModel.TransactionId,
                cardPAN = inputRequestModel.CardNumber,
                cardServiceValueObject_type = inputRequestModel.Type.ToSafeInt(),
                cardServiceValueObject_filterList1 = inputRequestModel.FilterList1,
                cardServiceValueObject_filterList2 = inputRequestModel.FilterList2,
                cardServiceValueObject_filterList4 = inputRequestModel.FilterList4,
                cardServiceValueObject_currency = inputRequestModel.Currency,
                cardServiceValueObject_cycle = inputRequestModel.Cycle.ToSafeInt(),
                cardServiceValueObject_applyTransactionFilter = inputRequestModel.ApplyTransactionFilter,
                cardServiceValueObject_amountOrCount = inputRequestModel.AmountOrCount,
                cardServiceValueObject_valueOfOnUs = inputRequestModel.ValueOfOnUs,
                cardServiceValueObject_cycleCount = inputRequestModel.CycleCount.ToSafeInt(),
                feeDepositNumber = inputRequestModel.FeeDepositNumber,
                feePayType = inputRequestModel.FeePayType,
                deviceIP = inputRequestModel.DeviceIp,
                terminalId = inputRequestModel.TerminalId,
                terminalTypeCode = inputRequestModel.TerminalTypeCode
            };

            dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                   requestId: dispatcherMessage.RequestId,
                   connectionName: connectionName,
                   connectionUriString: dispatcherMessage.GetEndPoint(),
                   content: content.ToSafeJson(),
                   writeQueue: "cardserviceitemIn",
                   readQueue: "cardserviceitemOut",
                   isAsync: false,
                   requestTimeout: dispatcherMessage.GetRequestTimeout(),
                   consumerListenerIsActive: true,
                   readWriteMode: QueueRequestReadWrite.TextMessage,
                   acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                   username: username,
                   password: password,
                   extraData: null,
                   priority: MsgPriority.VeryHigh,
                   sendNmsReplyTo: false);

            dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>
            {
                new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "method", "addCardServiceItem")
            };
        }
    }
}
