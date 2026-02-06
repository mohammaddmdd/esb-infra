using Newtonsoft.Json;

namespace Mediator.In.Cms.IssueAndSellGiftCard.Models
{
    public class ResponseModel
    {
        [JsonProperty("textOnGiftCard")]
        public string TextOnGiftCard { get; set; }

        [JsonProperty("PAN_PART1")]
        public string PANPart1 { get; set; }

        [JsonProperty("PAN_PART2")]
        public string PANPart2 { get; set; }

        [JsonProperty("PAN_PART3")]
        public string PANPart3 { get; set; }

        [JsonProperty("PAN_PART4")]
        public string PANPart4 { get; set; }

        [JsonProperty("CVV2")]
        public string CVV2 { get; set; }

        [JsonProperty("track1")]
        public string Track1 { get; set; }

        [JsonProperty("track2")]
        public string Track2 { get; set; }

        [JsonProperty("track3")]
        public string Track3 { get; set; }

        [JsonProperty("issueDate")]
        public string IssueDate { get; set; }

        [JsonProperty("expireDate")]
        public string ExpireDate { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("branchName")]
        public string BranchName { get; set; }

        [JsonProperty("track1AdditionalField")]
        public string Track1AdditionalField { get; set; }

        [JsonProperty("track3AdditionalField")]
        public string Track3AdditionalField { get; set; }

        [JsonProperty("PAN")]
        public string PAN { get; set; }

        [JsonProperty("CRN")]
        public string CRN { get; set; }

        [JsonProperty("accountType")]
        public string AccountType { get; set; }

        [JsonProperty("cifNO")]
        public string CifNO { get; set; }

        [JsonProperty("englishName")]
        public string EnglishName { get; set; }

        [JsonProperty("persianName")]
        public string PersianName { get; set; }

        [JsonProperty("nationalId")]
        public string NationalId { get; set; }

        [JsonProperty("cardGroupName")]
        public string CardGroupName { get; set; }

        [JsonProperty("enforcingBranchCode")]
        public string EnforcingBranchCode { get; set; }

        [JsonProperty("encryptedExpireDate")]
        public string EncryptedExpireDate { get; set; }

        [JsonProperty("docNumbers")]
        public string[] DocNumbers { get; set; }

        [JsonProperty("serviceRsCode")]
        public int ServiceRsCode { get; set; }

        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
