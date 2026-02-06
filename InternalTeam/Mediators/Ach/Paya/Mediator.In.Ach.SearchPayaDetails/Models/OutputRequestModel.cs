using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Mediator.In.Ach.SearchPayaDetails.Models
{
    public class OutputRequestModel
    {
        public string DebtorIban { get; set; }
        public string EndToEndId { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string FromTransactionDate { get; set; }
        public string ToTransactionDate { get; set; }
        public string State { get; set; }
        public long? FromAmount { get; set; }
        public long? ToAmount { get; set; }
        public string CreditorIban { get; set; }
        public string BankerId { get; set; }
        public string CreditorBic { get; set; }
        public int? FirstItem { get; set; }
        public int? PageCount { get; set; }
        public string RecieverFullName { get; set; }
        public string Branch { get; set; }
        public string TransactionId { get; set; }
        public string InstructionIdentification { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public string AsyncTrackerId { get; set; }
        public string DebtorBic { get; set; }
        public string TransferMoneyBillNumber { get; set; }
        public string TransactionCode { get; set; }

        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel, string debtorBic)
        {
            string recieverFullName = inputRequestModel.RecieverFullName;
            if (string.IsNullOrEmpty(recieverFullName))
            {
                recieverFullName = $"{inputRequestModel.ReceiverFirstName} {inputRequestModel.ReceiverLastName}";
            }
            var content = new OutputRequestModel
            {
                DebtorIban = inputRequestModel.SourceDepositNumberOrIban,
                EndToEndId = inputRequestModel.TransactionNumber,
                FromDate = inputRequestModel.FromDate,
                ToDate = inputRequestModel.ToDate,
                FromTransactionDate = inputRequestModel.FromTransactionDate,
                ToTransactionDate = inputRequestModel.ToTransactionDate,
                State = GetACHStatus(inputRequestModel.Status),
                FromAmount = inputRequestModel.FromAmount.ToSafeLong(),
                ToAmount = inputRequestModel.ToAmount.ToSafeLong(),
                CreditorIban = inputRequestModel.DestinationIban,
                FirstItem = inputRequestModel.FirstResult.ToSafeInt(),
                PageCount = inputRequestModel.MaxResult.ToSafeInt() !=1 ?  inputRequestModel.MaxResult.ToSafeInt() : 2,
                InstructionIdentification = inputRequestModel.FileUniqueIdentifier,
                RecieverFullName = recieverFullName,
                Branch = inputRequestModel.BranchCode,
                BankerId = inputRequestModel.BankerId,
                CreditorBic = inputRequestModel.Bank,
                DebtorBic = debtorBic,
                AsyncTrackerId = inputRequestModel.AsyncTrackerId,
                TransactionId = inputRequestModel.TransactionId,
                TransferMoneyBillNumber = inputRequestModel.TransferMoneyBillNumber,
                FromTime = inputRequestModel.FromTime,
                ToTime = inputRequestModel.ToTime,
                TransactionCode = inputRequestModel.TransactionCode
            };

            dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
              requestId: dispatcherMessage.RequestId,
              connectionName: dispatcherMessage.ApiOptions["ESB-ACH-QueueConnectionName"],
              connectionUriString: dispatcherMessage.GetEndPoint(),
              content: content.ToSafeJson(),
              writeQueue: "InquiryCTInput",
              readQueue: "InquiryCTOutput",
              isAsync: false,
              requestTimeout: dispatcherMessage.GetRequestTimeout(),
              consumerListenerIsActive: true,
              readWriteMode: QueueRequestReadWrite.TextMessage,
              acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
              username: dispatcherMessage.ApiOptions["ESB-ACH-QueueUsername"],
              password: dispatcherMessage.ApiOptions["ESB-ACH-QueuePassword"],
              extraData: null,
              priority: MsgPriority.VeryHigh);
        }

        private static string GetACHStatus(string coreStatus)
        {
            if (!string.IsNullOrEmpty(coreStatus) && StatusMapping.TryGetValue(coreStatus, out string value))
            {
                return value;
            }
            else
            {
                //throw new MediatorException("Core status not found", 1138);
                return coreStatus;
            }
        }

        private static readonly Dictionary<string, string> StatusMapping = new Dictionary<string, string>
        {
            //{ "CORE", "ACH" },
            { "ACH_CT_REGISTER_STATE", "Register" },
           // { "registered", "Register" },
            { "ACH_CT_CANCEL_STATE", "Cancel" },
            { "ACH_CT_CONFIRM_STATE", "Verify" },
            { "ACH_CT_CONFIRM_IN_ACH_BRANCH_STATE", "Verify" },
            { "confirmed", "Verify" },
            { "ACH_CT_WRITTEN_IN_FILE_STATE", "WriteFile" },
            { "sent", "WriteFile" },
            { "ACH_CT_REJECTED_BY_RR", "RejectByCentralBank" },
            { "centralbank_rejected", "RejectByCentralBank" },
            { "ACH_CT_ACCEPTED_BY_RR", "ConfirmedByCentralBank" },
            { "sent_recieved", "ConfirmedByCentralBank" },
            { "ACH_CT_REJECTED_BY_REJ_NOT_ISSUED", "RejectByCentralBankAndNotIssued" },
            { "ACH_CT_REJECTED_BY_DEST_BANK_STATE", "RejectByDestinationBank" },
            { "rejected", "RejectByDestinationBank" },
            { "ACH_CT_REJECTED_BY_DEST_BANK_STATE_NOT_ISSUED", "RejectByDestinationBankAndNotIssued" },
            { "registered", "Payed" },
            { "ACH_CT_REGISTER_AND_PAID_STATE", "Payed" },
            //{ "registered", "Reversing" },
            //{ "ACH_CT_CANCEL_STATE", "Reversing" }
        };
    }
}