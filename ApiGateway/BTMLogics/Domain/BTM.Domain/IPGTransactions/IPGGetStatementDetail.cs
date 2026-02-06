using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace BTM.Domain.IPGTransactions
{
    public class IPGGetStatementDetail : BaseTransactionModel
    {
        public string ReferenceNumber { get; set; }

        public long? SeqCounter { get; set; }

        public string MerchantCode { get; set; }

        public string TerminalCode { get; set; }

        public DateTime? TransactionDate { get; set; }

        public string CardNumber { get; set; }

        public string ClientIP { get; set; }

        public string ClientEmail { get; set; }

        public string AppName { get; set; }

        public string Pin2 { get; set; }

        public string Cvv2 { get; set; }

        public string ExpireMonth { get; set; }

        public string ExpireYear { get; set; }

        public int Result { get; set; }

        public string ClientMobileNumber { get; set; }

        public string EncryptCardNumber { get; set; }

        public string MaskedCardNumber { get; set; }

        public string HashedCardNumber { get; set; }

        public string ShivaCode { get; set; }

        public string UnqReferenceNumber { get; set; }

        public int IpgTransactionId { get; set; }

        [ForeignKey("IpgTransactionId")]
        public virtual IPGTransaction IPGTransaction { get; set; }
    }
}
