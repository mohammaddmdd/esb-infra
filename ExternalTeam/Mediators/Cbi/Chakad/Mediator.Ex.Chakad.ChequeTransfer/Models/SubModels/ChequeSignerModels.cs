using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.ChequeTransfer.Models.SubModels
{
    public class ChequeSignerInputRequest
    {
        [Description("اطلاعات مشتری امضاکننده حقیقی")]
        [JsonProperty(Required = Required.Always)]
        public RealSignerInputRequest Signer { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(0::9)=>1194")]
        public int LegalStamp { get; set; }
    }

    public class ChequeSignerOutputRequest
    {
        [JsonProperty("signer")]
        public RealSignerOutputRequest Signer { get; set; }

        [JsonProperty("legalStamp")]
        public int LegalStamp { get; set; }

        internal static ChequeSignerOutputRequest Create(ChequeSignerInputRequest chequeSigner)
        {
            if (chequeSigner == null) return null;
            return new ChequeSignerOutputRequest
            {
                LegalStamp = chequeSigner.LegalStamp,
                Signer = RealSignerOutputRequest.Create(chequeSigner.Signer)
            };
        }
    }
}
