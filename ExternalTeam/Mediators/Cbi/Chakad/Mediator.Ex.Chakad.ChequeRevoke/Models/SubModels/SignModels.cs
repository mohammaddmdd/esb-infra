using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Chakad.ChequeRevoke.Models.SubModels
{
    public class SignInputRequest
    {
        [Description("بسته داده ای امضاء مشتری")]
        public string Cms { get; set; }

        [Description("وضعیت امضا")]
        [JsonProperty(Required = Required.Always)]
        public int SigningStatus { get; set; }

        [Description("کد شهاب امضا کننده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string SignerShahabId { get; set; }

        [Description("نوع توکن مشتری")]
        [JsonProperty(Required = Required.Always)]
        public int TokenType { get; set; }

        [Description("کد شهاب مشتری حقوقی")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)=>1114")]
        public string SignerOrganizationShahabId { get; set; }

        [Description("مهر اشخاص حقوقی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(0::9)=>1114")]
        public int LegalStamp { get; set; }

        [Description("تاریخ ثبت امضاء")]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;Length(14:14)=>1114;PDateTime(yyyyMMddHHmmss)=>1207")]
        public string SignDate { get; set; }
    }

    public class SignOutputRequest
    {
        [JsonProperty("cms")]
        public string Cms { get; set; }

        [JsonProperty("signingStatus")]
        public int SigningStatus { get; set; }

        [JsonProperty("signerShahabId")]
        public string SignerShahabId { get; set; }

        [JsonProperty("tokenType")]
        public int TokenType { get; set; }

        [JsonProperty("signerOrganizationShahabId")]
        public string SignerOrganizationShahabId { get; set; }

        [JsonProperty("legalStamp")]
        public int LegalStamp { get; set; }

        [JsonProperty("signDate")]
        public string SignDate { get; set; }

        internal static SignOutputRequest Create(SignInputRequest sign)
        {
            if (sign == null) return null;

            return new SignOutputRequest
            {
                Cms = sign.Cms,
                LegalStamp = sign.LegalStamp,
                SignDate = sign.SignDate,
                SignerOrganizationShahabId = string.IsNullOrEmpty(sign.SignerOrganizationShahabId) ? string.Empty : sign.SignerOrganizationShahabId,
                SignerShahabId = sign.SignerShahabId,
                SigningStatus = sign.SigningStatus,
                TokenType = sign.TokenType
            };
        }
    }
}
