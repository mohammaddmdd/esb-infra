using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Charging.TopUpChargePurchase
{
    public class RequestModel
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ClientGuid { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ChargeType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TopUpType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string PAN { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string MobileNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ValidateLengthRange),10)]
        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int CompanyCode { get; set; }

        public string Desc { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TraceNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ReferenceNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string BranchIndex { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string RegionIndex { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string RequestDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string RequestTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TerminalType { get; set; }
        public string TerminalId { get; set; }


        public BcpRequestModel AsBcpRequestModel(string sender, string guid)
        {
            return new BcpRequestModel
            {
                Amount = this.Amount.ToString(),
                BranchIndex = this.BranchIndex,
                ChargeType = this.ChargeType.ToString(),
                CompanyCode = this.CompanyCode.ToString(),
                Desc = this.Desc,
                MobileNumber = this.MobileNumber,
                NationalCode = this.NationalCode,
                PAN = this.PAN,
                ProductId = "03",
                ReferenceNo = this.ReferenceNo,
                RegionIndex = this.RegionIndex,
                RequestDate = this.RequestDate,
                RequestTime = this.RequestTime,
                TerminalType = this.TerminalType,
                TopupType = this.TopUpType.ToString(),
                TraceNo = this.TraceNo,
                Guid = guid,
                Sender = sender, 
                TerminalId= TerminalId
            };
        }
    }

    public class BcpRequestModel 
    {
        public string Sender { get; set; }

        public string Guid { get; set; }

        public string ProductId { get; set; }

        public string ChargeType { get; set; }

        public string TopupType { get; set; }

        public string Amount { get; set; }

        public string PAN { get; set; }

        public string MobileNumber { get; set; }

        public string NationalCode { get; set; }

        public string CompanyCode { get; set; }

        public string Desc { get; set; }

        public string TraceNo { get; set; }

        public string ReferenceNo { get; set; }

        public string BranchIndex { get; set; }

        public string RegionIndex { get; set; }

        public string RequestDate { get; set; }

        public string RequestTime { get; set; }

        public string TerminalType { get; set; }
        public string TerminalId { get; set; }

    }


}
