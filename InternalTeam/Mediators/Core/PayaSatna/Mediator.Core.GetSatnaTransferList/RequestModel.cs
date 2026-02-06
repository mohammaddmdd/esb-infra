using Newtonsoft.Json;

namespace Mediator.Core.GetSatnaTransferList
{
    public class RequestModel
    {
        public int? FirstResult { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int MaxResult { get; set; }

        public string RequestFromDate { get; set; }

        public string RequestToDate { get; set; }

        public decimal? CostFrom { get; set; }

        public decimal? CostTo { get; set; }

        public string TransactionNumber { get; set; }

        public string CustomerNumber { get; set; }

        public string BranchCode { get; set; }

        public StatusType? StatusId { get; set; }

        public string ReferenceNumber { get; set; }

        public string DesIban { get; set; }

        public string ReceiverFirstName { get; set; }
        public string ReceiverLastName { get; set; }
    }

    public enum StatusType
    {
        REGISTERED_IN_BRANCH = 1,
        SENT_TO_CENTER,
        REJECTED_IN_BRANCH,
        READY_TO_SEND_TO_CENTRAL_BANK,
        REJECTED_IN_SATNA_BRANCH,
        REJECTED_CASH_RETURNED,
        SENT_TO_CENTER_AFTER_REJECTING_SEND,
        C2C_SENT_TO_CENTRAL_BANK,
        C2C_RECIEVED_UNAMBIGUOUS,
        C2C_RECIEVED_AMBIGUOUS,
        C2C_RECIEVED_APPROVED,
        C2C_RECIEVED_REJECTED,
        C2C_REJECTED_IN_DEST_BANK,
        C2C_EXIST_IN_FILE,
        C2C_PAYED_IN_FILE,
        C2C_NOT_PAYED_IN_FILE,
        REJECTED_IN_BRANCH_REJECTED_CASH_RETURNED,
        REJECTED_IN_SATNA_BRANCH_REJECTED_CASH_RETURNED,
        C2C_REJECTED_IN_DEST_BANK_REJECTED_CASH_RETURNED,
        C2C_REJECTED_IN_CENTRAL_BANK,
        C2C_PONIED_IN_CENTRAL_BANK
    }
}
