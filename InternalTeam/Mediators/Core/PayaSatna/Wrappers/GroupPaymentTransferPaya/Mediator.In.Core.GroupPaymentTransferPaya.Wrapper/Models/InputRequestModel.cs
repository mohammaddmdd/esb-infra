using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.GroupPaymentTransferPaya.Wrapper.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }
        public string TransactionBillNumber { get; set; } = "";

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DestinationIban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RecieverFullName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionDate { get; set; }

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

        public string DestBankCode
        {
            get
            {
                return DestinationIban.ToUpper().Replace("IR", "").Substring(3, 2);
            }
        }

        public string DetailType { get; set; }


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
        public string TransactionChannelType { get; set; }
        public bool? IsGroupCT { get; set; }
        public DateTime? RegistrationDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string DiscountPercent { get; set; }
        public List<Detail> SystemMetaData { get; set; }
        public string ProductTypeCode { get; set; }
        public string IsoCode { get; set; }
        public string BranchCode { get; set; }
    }
    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
    public class GroupPaymenAccountInfoInquiry
        {
        public string SourceDepNum { get; set; }
        public string IsoCode { get; set; }
        public string BranchCode { get; set; }

    }

    public class TokenModel
    {
        public Data ResultData { get; set; }
    }
    public class Data
    {
        public string AccessToken { get; set; }

    }
}



