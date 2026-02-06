using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Elasticsearch.Net.Specification.MachineLearningApi;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class TransferCardTransaction: BaseTransactionSmallModel
    {
        public string CardHolderName { get; set; }
        public string EncryptSourcePAN { get; set; }
        public string HashSourcePAN { get; set; }
        public string MaskSourcePAN { get; set; }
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
        public string SourceBin { get; set; }
        public string CardId { get; set; }
    }
}
