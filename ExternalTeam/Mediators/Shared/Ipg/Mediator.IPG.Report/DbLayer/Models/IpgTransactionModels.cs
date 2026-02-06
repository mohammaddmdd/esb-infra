using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.IPG.Report.DbLayer.Models
{
    [Serializable]
    public partial class IpgTransaction : TransactionObject
    {
        public string TransactionId { get; set; }

        public long? ReferenceNumber { get; set; }

        public DateTime? TransactionDate { get; set; }

        public long? TransKind { get; set; }

        public int IsSuccess { get; set; }

        public long? SeqCounter { get; set; }

        public long? Amount { get; set; }

        public int? RsCode { get; set; }

        public string Message { get; set; }

        public long? MTerminalType { get; set; }

        public string TermID { get; set; }

        public string MerchantCode { get; set; }

        public string UnqReferenceNumber { get; set; }

        public string MaskedCardNumber { get; set; }

        public string HashedCardNumber { get; set; }

        public string EncryptCardNumber { get; set; }

        public string ClientIP { get; set; }

        public string DestCardName { get; set; }                  
    }
}