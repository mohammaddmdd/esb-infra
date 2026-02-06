using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Satna.SearchSatnaDetails.Models
{
    public class OutputRequestModel
    {
        public int? FirstResult { get; set; }
        public int? MaxResult { get; set; }
        public string RequestFromDate { get; set; }
        public string RequestToDate { get; set; }
        public string FromAmount { get; set; }
        public string ToAmount { get; set; }
        public string TransactionNumber { get; set; }
        public string CustomerNumber { get; set; }
        public string BranchCode { get; set; }
        public string Status { get; set; }
        public string TypeId { get; set; }
        public string ReferenceNumber { get; set; }
        public string DestinationIban { get; set; }
        public string ReceiverFirstName { get; set; }
        public string ReceiverLastName { get; set; }
        public string SourceDepositNumberOrIban { get; set; }
        public string UserReferenceNumber { get; set; }
        public string TransactionId { get; set; }
        public string RequestFromTime { get; set; }
        public string RequestToTime { get; set; }

        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var sourceIban = dispatcherMessage.GetExtraValue<string>("SOURCE_IBAN_FOR_SATNA") ?? inputRequestModel.SourceDepositNumberOrIban;

            var content = new OutputRequestModel
            {
                FirstResult = inputRequestModel.FirstResult,
                MaxResult = inputRequestModel.MaxResult,
                RequestFromDate = inputRequestModel.RequestFromDate,
                RequestToDate = inputRequestModel.RequestToDate,
                FromAmount = inputRequestModel.FromAmount,
                ToAmount = inputRequestModel.ToAmount,
                TransactionNumber = inputRequestModel.TransactionNumber,
                CustomerNumber = inputRequestModel.CustomerNumber,
                BranchCode = inputRequestModel.BranchCode,
                Status = GetSatnaStatus(inputRequestModel.Status),
                TypeId = string.IsNullOrEmpty(inputRequestModel.TypeId) ? "C2C" : inputRequestModel.TypeId,
                ReferenceNumber = inputRequestModel.ReferenceNumber,
                DestinationIban = inputRequestModel.DestinationIban,
                ReceiverFirstName = inputRequestModel.ReceiverFirstName,
                ReceiverLastName = inputRequestModel.ReceiverLastName,
                SourceDepositNumberOrIban = sourceIban,
                UserReferenceNumber = inputRequestModel.UserReferenceNumber,
                TransactionId = inputRequestModel.TransactionId,
                RequestFromTime = inputRequestModel.RequestFromTime,
                RequestToTime = inputRequestModel.RequestToTime,
            };

            dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
              requestId: dispatcherMessage.RequestId,
              connectionName: dispatcherMessage.GetEndPoint(),// dispatcherMessage.ApiOptions["ESB-SearchSatna-QueueConnectionName"],
              connectionUriString: dispatcherMessage.GetEndPoint(),
              content: content.ToSafeJson(),
              writeQueue: "SatnaInquiryInput",
              readQueue: "SatnaInquiryOutput",
              isAsync: false,
              requestTimeout: dispatcherMessage.GetRequestTimeout(),
              consumerListenerIsActive: true,
              readWriteMode: QueueRequestReadWrite.TextMessage,
              acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
              username: dispatcherMessage.ApiOptions["ESB-Satna-QueueUsername"],
              password: dispatcherMessage.ApiOptions["ESB-Satna-QueuePassword"],
              extraData: null,
              sendNmsReplyTo: true,
              priority: MsgPriority.VeryHigh);
            
        }

        private static string GetSatnaStatus(string coreStatus)
        {
            if (!string.IsNullOrEmpty(coreStatus) && StatusMapping.TryGetValue(coreStatus, out string value))
            {
                return value;
            }
            else
            {
                return coreStatus;
            }
        }

        private static readonly Dictionary<string, string> StatusMapping = new Dictionary<string, string>
        {
            { "Satna_REGISTERED_IN_BRANCH", "REGISTERED_IN_BRANCH" },
            { "Satna_SENT_TO_CENTER", "SENT_TO_CENTER" },
            { "Satna_REJECTED_IN_BRANCH", "REJECTED_IN_BRANCH" },
            { "Satna_READY_TO_SEND_TO_CENTRAL_BANK", "READY_TO_SEND_TO_CENTRAL_BANK" },
            { "Satna_REJECTED_IN_SATNA_BRANCH", "REJECTED_IN_SATNA_BRANCH" },
            { "Satna_REJECTED_CASH_RETURNED", "REJECTED_CASH_RETURNED" },
            { "Satna_SENT_TO_CENTER_AFTER_REJECTING_SEND", "SENT_TO_CENTER_AFTER_REJECTING_SEND" },
            { "Satna_C2C_SENT_TO_CENTRAL_BANK", "C2C_SENT_TO_CENTRAL_BANK" },
            { "Satna_C2C_RECIEVED_UNAMBIGUOUS", "C2C_RECIEVED_UNAMBIGUOUS" },
            { "Satna_C2C_RECIEVED_AMBIGUOUS", "C2C_RECIEVED_AMBIGUOUS" },
            { "Satna_C2C_RECIEVED_APPROVED", "C2C_RECIEVED_APPROVED" },
            { "Satna_C2C_RECIEVED_REJECTED", "C2C_RECIEVED_REJECTED" },
            { "Satna_C2C_REJECTED_IN_DEST_BANK", "C2C_REJECTED_IN_DEST_BANK" },
            { "Satna_C2C_EXIST_IN_FILE", "C2C_EXIST_IN_FILE" },
            { "Satna_C2C_PAYED_IN_FILE", "C2C_PAYED_IN_FILE" },
            { "Satna_C2C_NOT_PAYED_IN_FILE", "C2C_NOT_PAYED_IN_FILE" },
            { "Satna_REJECTED_IN_BRANCH_REJECTED_CASH_RETURNED", "REJECTED_IN_BRANCH_REJECTED_CASH_RETURNED" },
            { "Satna_REJECTED_IN_SATNA_BRANCH_REJECTED_CASH_RETURNED", "REJECTED_IN_SATNA_BRANCH_REJECTED_CASH_RETURNED" },
            { "Satna_C2C_REJECTED_IN_DEST_BANK_REJECTED_CASH_RETURNED", "C2C_REJECTED_IN_DEST_BANK_REJECTED_CASH_RETURNED" },
            { "Satna_C2C_REJECTED_IN_CENTRAL_BANK", "C2C_REJECTED_IN_CENTRAL_BANK" },
            { "Satna_C2C_PONIED_IN_CENTRAL_BANK", "C2C_PONIED_IN_CENTRAL_BANK" },
        };
    }
}