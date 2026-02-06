using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.IPGTransactions
{
    [Serializable]
    public class IPGTransaction : BaseTransactionModel
    {             
        public string ReferenceNumber { get; set; } 
        
        public DateTime? TransactionDate { get; set; }    
        
        public long? SeqCounter { get; set; }
        
        public decimal? Amount { get; set; }               

        public long? MTerminalType { get; set; }        
        
        public string TermId { get; set; }

        public string MerchantCode { get; set; }

        public string UnqReferenceNumber { get; set; }
        
        public string MaskedCardNumber { get; set; }
        
        public string HashedCardNumber { get; set; }
        
        public string EncryptCardNumber { get; set; }

        public virtual List<IPGCardInfoDetail> IPGCardInfoDetails { get; set; }

        public virtual List<IPGTransferCardDetail> IPGTransferCardDetails { get; set; }

        public virtual List<IPGInstallmentPaymentDetail> IPGInstallmentPaymentDetails { get; set; }

        public virtual List<IPGGetBalanceDetail> IPGGetBalanceDetails { get; set; }

        public virtual List<IPGGetStatementDetail> IPGGetStatementDetails { get; set; }

        public virtual List<IPGGetAccountInformationDetail> IPGGetAccountInformationDetails { get; set; }

        public virtual List<IPGChargeCardDetail> IPGChargeCardDetails { get; set; }

        public virtual List<IPGTransferFromCardToAccountDetail> IPGTransferFromCardToAccountDetails { get; set; }

        public virtual List<IPGBillPaymentDetail> IPGBillPaymentDetails { get; set; }
    }
}
