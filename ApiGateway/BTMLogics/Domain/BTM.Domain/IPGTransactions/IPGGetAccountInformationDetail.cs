using System.ComponentModel.DataAnnotations.Schema;
using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.IPGTransactions
{
    public class IPGGetAccountInformationDetail : BaseTransactionModel
    {
        public string ReferenceNumber { get; set; }

        public long? SeqCounter { get; set; }

        public string MerchantCode { get; set; }

        public string TerminalCode { get; set; }

        public DateTime? TransactionDate { get; set; }

        public string CardNumber { get; set; }

        public string ClientIP { get; set; }

        public string ClientEmail { get; set; }

        public string DestinationAccountNumber { get; set; }

        public string AppName { get; set; }

        public int Result { get; set; }

        public string ClientMobileNumber { get; set; }

        public string EncryptCardNumber { get; set; }

        public string MaskedCardNumber { get; set; }

        public string HashedCardNumber { get; set; }

        public string UnqReferenceNumber { get; set; }

        public string ShivaCode { get; set; }

        public int IpgTransactionId { get; set; }

        [ForeignKey("IpgTransactionId")]
        public virtual IPGTransaction IPGTransaction { get; set; }
    }
}
