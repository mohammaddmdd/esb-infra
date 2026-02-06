using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Pichak.TransferCheque.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public PureHolder Holder { get; set; }

        public List<PureReceiver> Receivers { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<PureSigner> Signers { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(0,1)=>1194")]
        public int AcceptTransfer { get; set; }

        public int? GiveBack { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:250)=>1114")]
        public string Description { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(26:26)=>1114")]
        public string ToIban { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(4:4)=>1114")]
        public string Reason { get; set; }

        internal void Validate()
        {
            var errorList = new List<ErrorItem>();

            if (!Signers.Any())
                errorList.Add(new ErrorItem { Code = 1313, ParamName = "Signers", ParamPath = "Signers" });

            if (errorList.Any())
                throw new MediatorException("InvalidRequest", 1038, errorList);
        }
    }

    public class PureHolder
    {
        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }

    public class PureReceiver
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:250)=>1114")]
        public string Name { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }

    public class PureSigner
    {
        [JsonProperty(Required = Required.Always)]
        public NaturalSigner Signer { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int LegalStamp { get; set; }
    }

    public class NaturalSigner
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:250)=>1114")]
        public string Name { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }
}
