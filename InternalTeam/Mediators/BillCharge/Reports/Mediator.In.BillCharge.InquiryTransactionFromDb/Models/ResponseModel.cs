using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.In.BillCharge.InquiryTransactionFromDb.Models
{
    public class OracleResponse
    {
        public string GUID { get; set; }
        public string BILLID { get; set; }
        public string PAYMENTID { get; set; }
        public string ORGANIZATIONTYPE { get; set; }
        public string PERIOD { get; set; }
        public string COMPANYCODE { get; set; }
        public TransactionKind? TRANSACTIONTYPE { get; set; }
        public int? ISSUCCESS { get; set; }
        public int? STATE { get; set; }
        public string TRACENO { get; set; }
        public string REFERENCENO { get; set; }
    }

}
