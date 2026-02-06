using Mediator.In.Ach.TransferPaya.Enums;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;

namespace Mediator.In.Ach.TransferPaya.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public Decimal Amount { get; set; }
        public string TransactionBillNumber { get; set; } = "";

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DestinationIban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RecieverFullName { get; set; }

        public string SourceDepNum { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Description { get; set; }

        public string SrcComment { get; set; }

        public string DestComment { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string NationalCode { get; set; }

        public string PhoneNumber { get; set; }

        public string MobileNumber { get; set; }

        public string Address { get; set; }
        public string CommissionDepositNumber { get; set; }

        public List<Detail> ItemUserMetaData { get; set; }

        public List<Detail> SystemMetaData { get; set; }

        public string GuildCode { get; set; }
        public string Wallet { get; set; }

        public string DestBankCode
        {
            get
            {
                return DestinationIban.ToUpper().Replace("IR", "").Substring(3, 2);
            }
        }

        public bool IsAutoVerify { get; set; }

        public string SourceTMBillNumber { get; set; } = "";

        public string SenderReturnDepositNumber { get; set; } = "";

        public string FullName { get; set; }

        public string ShahabCode { get; set; }

        public string SentToCentralBankIban { get; set; }

        public bool IsFromBox { get; set; }

        public TransactionChannelType? TransactionChannelType { get; set; }

        public string BaseTransactionId { get; set; }

        public string BranchCode { get; set; }

        public string AsyncTrackerId { get; set; }
        
        public bool IsRealGroupCT { get; set; } = false;

        public bool Reversible { get; set; } = true;

        public string AccessToken { get; set; }
        
        public string BranchClient { get; set; }
        
        public string CustomerNumber { get; set; }
        
        public string DetailType { get; set; }
        
        public string Email { get; set; }

        public string PostalCode { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string CurrentBranch { get; set; }
        public string TransactionDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string DiscountPercent { get; set; }
        public string PodToken { get; set; }
        public string ProductTypeCode { get; set; }

        public string BranchUsername { get; set; }
        public string BranchPassword { get; set; }


    }

    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

}