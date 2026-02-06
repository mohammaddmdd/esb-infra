using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.GetSatnaReferenceNumberByTransactionCode.Models
{
    public class SatnaB2CModel
    {

        public string TransactionId { get; set; }
        public string Amount { get; set; }
        public string DetailType { get; set; }
        public string Description { get; set; }
        public string SourceAccount { get; set; }
        public string RecieverNameOrCompanyType { get; set; }
        public string RecieverFamilyNameOrCompanyName { get; set; }
        public string DestinationIban { get; set; }
        public string InstructionId { get; set; }
        public string RecieverPhoneNumber { get; set; }
        public string RecieverNationalCode { get; set; }
        public string DestinationBankCode { get; set; }
        public string RecieverPostalCode { get; set; }
        public string UserReferenceNumber { get; set; }
        public string TransactionCode { get; set; }

        public string CreationDate { get; set; }
        public string CreationTime { get; set; }
        public string CurrencyId { get; set; }
        public string Currency { get; set; }
        public string DestinationBank { get; set; }
        public string ReferenceNumber { get; set; }
        public string SourceBankCode { get; set; }
        public string SourceBank { get; set; }
        public string Status { get; set; }
        public string TransactionChannel { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DestBankCode { get; set; }

    }
} 