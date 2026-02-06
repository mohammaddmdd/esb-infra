using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace BTM.Domain.IPGTransactions
{
    public class IPGCardInfoDetail : BaseTransactionModel
    {     
        public string ReferenceNumber { get; set; }

        public DateTime? TransactionDate { get; set; }

        public long? SwitchTerminalType { get; set; }

        public long? SwitchOriginalTerminalType { get; set; }

        public string Email { get; set; }

        public string AppName { get; set; }

        public string EncryptDestinationPAN { get; set; }

        public string MaskDestinationPAN { get; set; }

        public string HashDestinationPAN { get; set; }

        public string PhoneNumber { get; set; }

        public string UserAgent { get; set; }

        public string DeviceId { get; set; }

        public string Platform { get; set; }

        public string ClientIp { get; set; }

        public int IpgTransactionId { get; set; }

        [ForeignKey("IpgTransactionId")]
        public virtual IPGTransaction IPGTransaction { get; set; }
    }
}
