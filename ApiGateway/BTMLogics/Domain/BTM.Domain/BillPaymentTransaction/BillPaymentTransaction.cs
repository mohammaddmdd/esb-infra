using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace BTM.Domain.BillPaymentTransaction
{
    public class BillPaymentTransaction : BaseTransactionModel
    {
        #region Input
        public string MaskCardNumber { get; set; }
        public string EncryptCardNumber { get; set; }
        public string HashCardNumber { get; set; }
        public string Email { get; set; }
        public string ClientIP { get; set; }
        public string BillIdentificationArg { get; set; }
        public string PaymentIdentificationArg { get; set; }
        public int? DestCommandID { get; set; }
        public string Terminal { get; set; }
        public int? MerchantCode { get; set; }
        public int? TerminalCode { get; set; }
        public string Mobile { get; set; }
        public DateTime? TransactionDate { get; set; }
        public decimal? Amount { get; set; }
        public string Track2 { get; set; }
        public string PinBlock { get; set; }
        public string AppName { get; set; }
        public bool? IsUndefinedBill { get; set; }
        #endregion
        #region Output
        public string ErrorCode { get; set; }
        public string SeqNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime? TransDate { get; set; }
        #endregion
    }
}
