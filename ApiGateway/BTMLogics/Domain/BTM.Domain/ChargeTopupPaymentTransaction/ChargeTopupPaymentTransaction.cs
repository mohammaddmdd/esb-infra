using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace BTM.Domain.ChargeTopupPaymentTransaction
{
    public class ChargeTopupPaymentTransaction : BaseTransactionModel
    {
        public string MaskCardNumber { get; set; }
        public string EncryptCardNumber { get; set; }
        public string HashCardNumber { get; set; }
        public string Email { get; set; }
        public string ClientIP { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string Terminal { get; set; }
        public long? MerchantCode { get; set; }
        public int? TerminalCode { get; set; }
        public string ProductCode { get; set; }
        public int? CardAmount { get; set; }
        public string Mobile { get; set; }
        public string CardHolderMobileNo { get; set; }
        public string AppName { get; set; }
        public int? ChargeCompany { get; set; }
        public string VerifyIndex { get; set; }
        public string SeqNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime? TransDate { get; set; }
        public string UnqReferenceNumber { get; set; }
    }
}
