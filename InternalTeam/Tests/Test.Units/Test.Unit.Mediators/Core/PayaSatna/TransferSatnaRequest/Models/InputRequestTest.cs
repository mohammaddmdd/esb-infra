using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Core.PayaSatna.TransferSatnaRequest.Models
{
    public class InputRequestTest
    {
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        public string DestionationDepNum { get; set; }
        public string DestinationDepNum { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string RecieverName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string RecieverLastname { get; set; }


        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TransactionDate { get; set; }

        public string SourceDepNum { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Description { get; set; }
        public string CommissionDepositNumber { get; set; }

        private string detailType;

        public string DetailType
        {
            get => Enum.TryParse<DetailTypeEnum>(detailType, out var _detailType) ? ((int)_detailType).ToString() : "";
            set => detailType = value;
        }




        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TransactionId { get; set; }


        public string DestBankCode
        {
            get
            {
                return DestionationDepNum.Substring(5, 2);
            }
        }

        public bool IsAutoVerify { get; set; }

        public bool Reversible { get; set; } = true;
        public string TransactionBillNumber { get; set; }
        public string SenderReturnDepositNumber { get; set; } = "";
        public string SenderCustomerNumber { get; set; } = "";
        public string UserName { get; set; }
        public string Password { get; set; }
        public string CurrentBranch { get; set; }
        public string Client { get; set; }
        public string SentToCentralBankIban { get; set; }
        public string SenderShahabCode { get; set; }
        public string SenderPostalCode { get; set; }
        public string SenderNationalCode { get; set; }
        public string SenderNameOrCompanyType { get; set; }
        public string SenderFamilyNameOrCompanyName { get; set; }
        public bool IsFromBox { get; set; }
    }
}