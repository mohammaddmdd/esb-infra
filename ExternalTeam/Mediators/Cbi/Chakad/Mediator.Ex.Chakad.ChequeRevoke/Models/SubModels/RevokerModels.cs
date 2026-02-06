using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Chakad.ChequeRevoke.Models.SubModels
{
    public class RevokerInputRequest
    {
        [Description("شماره شهاب درخواست دهنده ابطال چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [Description("کد شناسایی درخواست دهنده ابطال چک	")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی")]
        [JsonProperty(Required = Required.Always)]        
        public int IdType { get; set; }
    }

    public class RevokerAgentInputRequest
    {
        [Description("شماره شهاب مشتری")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [Description("کد شناسایی ارائه دهنده درخواست مسدودی چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی مشتری	")]
        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }

    public class RevokerAgentOutputRequest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        internal static RevokerAgentOutputRequest Create(RevokerAgentInputRequest revoker)
        {
            if (revoker == null) return null;

            return new RevokerAgentOutputRequest
            {
                IdCode = revoker.IdCode,
                IdType = revoker.IdType,
                ShahabId = revoker.ShahabId,
            };
        }
    }

    public class RevokerOutputRequest
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }

        internal static RevokerOutputRequest Create(RevokerInputRequest revoker)
        {
            if (revoker == null) return null;

            return new RevokerOutputRequest
            {
                IdCode = revoker.IdCode,
                IdType = revoker.IdType,
                ShahabId = revoker.ShahabId,
            };
        }
    }
}
