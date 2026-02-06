using Newtonsoft.Json;

namespace Mediator.Merat.CheckDocumentComplete
{
    public class ResponseModel
    {
        [JsonProperty("data")]
        public Data Data { get; set; }

        [JsonProperty("meta")]
        public Meta Meta { get; set; }
    }

    public class Data
    {
        [JsonProperty("message")]
        public object Message { get; set; }

        [JsonProperty("result")]
        public Result Result { get; set; }

        [JsonProperty("additionalInfo")]
        public object AdditionalInfo { get; set; }
    }
    public class AdditionalInfo
    {
        [JsonProperty("message")]
        public Message Message { get; set; }

        [JsonProperty("path")]
        public string Path { get; set; }
    }
    public class Message
    {
        [JsonProperty("fa")]
        public string Fa { get; set; }

        [JsonProperty("en")]
        public string En { get; set; }
    }
    public class Result
    {
        [JsonProperty("NAME")]
        public string Name { get; set; }

        [JsonProperty("FAMILY_NAME")]
        public string FamilyName { get; set; }

        [JsonProperty("NATIONAL_CODE")]
        public string NationalCode { get; set; }

        [JsonProperty("DEBT_CEILING")]
        public long? DebtCeiling { get; set; }

        [JsonProperty("REPAY_MONTHLY_INSTALLMENT")]
        public long? RepayMonthlyInstallment { get; set; }

        [JsonProperty("DEBT_CELING_EXPIRED")]
        public long? DebtCelingExpired { get; set; }

        [JsonProperty("REPAY_MONTHLY_INSTALLMENT_EXPIRED")]
        public long? RepayMonthlyInstallmentExpired { get; set; }


        [JsonProperty("fa")]
        public string Fa { get; set; }
        [JsonProperty("en")]
        public string EN { get; set; }
    }

    public class Meta
    {
        [JsonProperty("shamsiDate")]
        public string ShamsiDate { get; set; }
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("sourceType")]
        public string SourceType { get; set; }

        [JsonProperty("sourceName")]
        public string SourceName { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }
    }
}
