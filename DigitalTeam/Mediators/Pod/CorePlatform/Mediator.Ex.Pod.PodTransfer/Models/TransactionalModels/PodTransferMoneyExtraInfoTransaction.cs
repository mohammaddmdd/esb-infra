using Mediator.Ex.Pod.PodTransfer.Models.InputRequestModels;
using System;

namespace Mediator.Ex.Pod.PodTransfer.Models.TransactionalModels
{
    [Serializable]
    public class PodTransferMoneyExtraInfoTransaction
    {
        public string SourceIban { get; set; }

        public string DestinationIban { get; set; }

        public string ReceiverFullName { get; set; }

        public string DocumentItemRelateBranchCode { get; set; }

        public string DocumentItemRelateBranchName { get; set; }

        public string ReferenceNumber { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string SenderFullName { get; set; }

        public int? DetailTypeId { get; set; }

        public string DetailType { get; set; }

        public string SenderFirstName { get; set; }

        public string SenderLastName { get; set; }

        public string PaymentBillNumber { get; set; }

        public int? IsCash { get; set; }

        public string RequestNationalCode { get; set; }

        public string TransactionType { get; set; }

        public string TransactionId { get; set; }


        internal static PodTransferMoneyExtraInfoTransaction Create(InputRequestBase inputRequest)
        {
            return new PodTransferMoneyExtraInfoTransaction()
            {
                SourceIban = inputRequest.ExtraInfo?.SourceIban,
                DestinationIban = inputRequest.ExtraInfo?.DestinationIban,
                ReceiverFullName = inputRequest.ExtraInfo?.ReceiverFullName,
                DocumentItemRelateBranchCode = inputRequest.ExtraInfo?.DocumentItemRelateBranchCode,
                DocumentItemRelateBranchName = inputRequest.ExtraInfo?.DocumentItemRelateBranchName,
                ReferenceNumber = inputRequest.ExtraInfo?.ReferenceNumber,
                FirstName = inputRequest.ExtraInfo?.FirstName,
                LastName = inputRequest.ExtraInfo?.LastName,
                SenderFullName = inputRequest.ExtraInfo?.SenderFullName,
                DetailTypeId = inputRequest.ExtraInfo?.DetailTypeId,
                DetailType = inputRequest.ExtraInfo?.DetailType,
                SenderFirstName = inputRequest.ExtraInfo?.SenderFirstName,
                SenderLastName = inputRequest.ExtraInfo?.SenderLastName,
                PaymentBillNumber = inputRequest.ExtraInfo?.PaymentBillNumber,
                IsCash = inputRequest.ExtraInfo?.IsCash,
                RequestNationalCode = inputRequest.ExtraInfo?.RequestNationalCode,
                TransactionType = inputRequest.ExtraInfo?.TransactionType,
                TransactionId = inputRequest.TransactionId
            };
        }
    }
}
