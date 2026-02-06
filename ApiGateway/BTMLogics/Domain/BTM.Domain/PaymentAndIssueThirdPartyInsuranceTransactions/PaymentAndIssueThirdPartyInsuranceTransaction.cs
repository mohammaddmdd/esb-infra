using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System;

namespace BTM.Domain.PaymentAndIssueThirdPartyInsuranceTransactions
{
    public class PaymentAndIssueThirdPartyInsuranceTransaction : BaseTransactionModel
    {
        public string ErrorCode { get; set; }
        public string PaymentId { get; set; }
        public int DestCommandID { get; set; }
        public string CardNumber { get; set; }
        public string BillIdentificationArg { get; set; }
        public string PaymentIdentificationArg { get; set; }
        public string Terminal { get; set; }
        public decimal Amount { get; set; }
        public string SeqNumber { get; set; }
        public string RefrenceNumber { get; set; }
        public DateTime? TransDate { get; set; }
    }

}
