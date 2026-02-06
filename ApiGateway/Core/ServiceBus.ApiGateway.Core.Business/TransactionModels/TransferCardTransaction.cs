using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    public class TransferCardTransaction:TransactionObject
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string TransactionId { get; set; }
        public string CardHolderName { get; set; }
        public string MaskSourcePAN { get; set; }
        public string EncryptSourcePAN { get; set; }
        public string HashSourcePAN { get; set; }
        public string MaskDestinationPAN { get; set; }
        public string EncryptDestinationPAN { get; set; }
        public string HashDestinationPAN { get; set; }
        public long Amount { get; set; }
        public string SecurityControl { get; set; }
        public string SpecialNumber { get; set; }// hub referenceNumber
        public string ClientIp { get; set; }
        public string MerchantId { get; set; }
        public string TermId { get; set; }
        public string TerminalType { get; set; }
        public string ShaparakTID { get; set; }//hub transactionId
        public int SeqNumber { get; set; }//hub stan
        public string ApprovalCode { get; set; }
        public string ReferenceNumber { get; set; }//hub rrn
        public string AdditionalResponseData { get; set; }
        public string SecurityFactor { get; set; }
        public Nullable<DateTime> TransactionDate { get; set; }
        public Nullable<DateTime> RegistrationDate { get; set; }
        public string Error { get; set; }
        public bool AutoVerify { get; set; }
        public bool IsShaparak { get; set; }
        public string CardId { get; set; }
    }
}
