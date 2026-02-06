using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
    [Serializable]
    public class SatnaB2CTransaction : TransactionObject
    {
        public string TransactionId { get; set; }
        public string Amount { get; set; }
        public string DetailType { get; set; }
        public string Description { get; set; }
        public string SourceAccount { get; set; }
        public string RecieverNameOrCompanyType { get; set; }
        public string RecieverFamilyNameOrCompanyName { get; set; }
        public string DestinationIban { get; set; }
        public string DestBankCode { get; set; }
        public string InstructionId { get; set; }
        public string RecieverPhoneNumber { get; set; }
        public string RecieverNationalCode { get; set; }
        public string RecieverPostalCode { get; set; }
        public string ReferenceNumber { get; set; }
        public string Status { get; set; }
        public string TransactionChannel { get; set; }
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string UserReferenceNumber { get; set; }
        public string ErrorCode { get; set; }
        public string TransactionCode { get; set; }
        public string Branch { get; set; }
        public string TransactionNumber { get; set; }
        public bool IsAutoVerify { get; set; }
        public bool IsDirectVerify { get; set; }
        public bool? IsNewSatna { get; set; } = false; 
    }
}
