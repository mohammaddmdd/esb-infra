using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.TopUpGeneral.Inquiry.Models.SubModels
{
    #region Ebtekar

    public class EbtekarInputData
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SaleID { get; set; }

        public string Operator { get; set; }
    }

    #endregion

    #region ParsianTopup

    public class ParsianInputData
    {
        [JsonProperty(Required = Required.Always)]
        public long ReferenceId { get; set; }
    }

    #endregion
}
