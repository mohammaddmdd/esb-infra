using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Chakad.ChequeRevoke.Models.SubModels
{
    public class RevokeChequeInputRequest
    {
        [Description("شناسه صیاد چک مورد نظر")]
        [JsonProperty(Required =Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        [Description("داده های مشتری ابطال کننده چک")]
        [JsonProperty(Required = Required.Always)]        
        public RevokerInputRequest Revoker { get; set; }

        [Description("اطلاعات امضاء کننده تراکنش ابطال چک")]
        public RevokerAgentInputRequest RevokerAgent { get; set; }

        [Description("تاریخ خورشیدی ارسال درخواست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;NumericString=>1194;Length(14:14)=>1114;PDateTime(yyyyMMddHHmmss)=>1207")]
        public string RevokeDate { get; set; }
    }

    public class RevokeChequeOutputRequest
    {
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [JsonProperty("revoker")]
        public RevokerOutputRequest Revoker { get; set; }

        [JsonProperty("revokerAgent")]
        public RevokerAgentOutputRequest RevokerAgent { get; set; }

        [JsonProperty("revokeDate")]
        public string RevokeDate { get; set; }

        internal static RevokeChequeOutputRequest Create(RevokeChequeInputRequest revoke)
        {
            if (revoke == null) return null;
            return new RevokeChequeOutputRequest
            {
                RevokeDate = revoke.RevokeDate,
                Revoker = RevokerOutputRequest.Create(revoke.Revoker),
                RevokerAgent = RevokerAgentOutputRequest.Create(revoke.RevokerAgent),
                SayadId = revoke.SayadId,
            };
        }
    }
}
