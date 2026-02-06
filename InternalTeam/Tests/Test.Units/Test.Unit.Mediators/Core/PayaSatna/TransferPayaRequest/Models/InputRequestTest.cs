using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Core.PayaSatna.TransferPayaRequest.Models
{
    public class InputRequestTest
    {
        private string detailType;

        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }
        
        public string TransactionBillNumber { get; set; } = "";

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string DestinationIban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string RecieverFullName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TransactionDate { get; set; }

        public string SourceDepNum { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Description { get; set; }

        public string SrcComment { get; set; }

        public string DestComment { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TransactionId { get; set; }

        public string NationalCode { get; set; }

        public string PhoneNumber { get; set; }

        public string MobileNumber { get; set; }

        public string Address { get; set; }

        public string CommissionDepositNumber { get; set; }

        public string DestBankCode
        {
            get
            {
                return DestinationIban.Substring(5, 2);
            }
        }

        public string DetailType
        {
            get => Enum.TryParse<DetailTypeEnum>(detailType, out var _detailType) ? ((int)_detailType).ToString() : "";
            set => detailType = value;
        }

        public bool IsAutoVerify { get; set; }
        
        public bool Reversible { get; set; } = true;
        
        public string CustomerNumber { get; set; } = "";
        
        public string SourceTMBillNumber { get; set; } = "";
        
        public string SenderReturnDepositNumber { get; set; } = "";
        
        public string UserName { get; set; }
        
        public string Password { get; set; }
        
        public string CurrentBranch { get; set; }
        
        public string Client { get; set; }
        
        public string FullName { get; set; }
        
        public string ShahabCode { get; set; }
        
        public string PostalCode { get; set; }
        
        public string Nationality { get; set; }
        
        public string SentToCentralBankIban { get; set; }
        
        public bool IsFromBox { get; set; }

        public string GlobalInputBody { get; set; }

        public string TransactionChannelType { get; set; }

        public string AsyncTrackerId { get; set; }
    }
}
