using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System;

namespace BTM.Domain.ThirdPartyPaymentTransactions
{
    public class ThirdPartyPaymentTransaction: BaseTransactionModel
    {
        public int MerchantCode { get; set; }
        public int TerminalCode { get; set; }
        public string MaskCardNumber { get; set; }
        public string HashCardNumber { get; set; }
        public string EncryptCardNumber { get; set; }

        public decimal Amount { get; set; }
        public int Company { get; set; }
        public string CompanyName { get; set; }
        public string Email { get; set; }
        public string ClientIP { get; set; }
        public string Terminal { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string AppName { get; set; }
        public string CardHolderMobileNo { get; set; }


        public string ErrorCode { get; set; }
        public string SeqNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime? TransDate { get; set; }
    }
}
