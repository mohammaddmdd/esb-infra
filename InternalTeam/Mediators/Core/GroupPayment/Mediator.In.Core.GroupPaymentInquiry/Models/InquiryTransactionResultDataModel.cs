

using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.In.Core.GroupPaymentInquiry.Models
{
    public class InquiryTransactionResultDataModel
    {
        public string SourceDeposit { get; set; }
        public string RefundDeposit { get; set; }
        public string SourceDepositCommission { get; set; }
        public long? ThresholdAmount { get; set; }
        public string RecordErrorsList { get; set; }
        public TransactionState TransactionStatus { get; set; }
        public ProgressState ProgressState { get; set; }
        public string CustomerNumber { get; set; }
        public string DateTime { get; set; }

    }
}
