using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Psp.ShopPinInquiry
{
    public class InputRequestModel
    {
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        //public string Token { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string InvoiceId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194;WhiteList(93,94,95,96,97,200093,200095,200094,200098)=>2080")]
        public string ProductCode { get; set; }

        //internal void ValidateRequest()
        //{
        //    if (!new[] {"93","97","95","94","96","200093","200094","200095","200098" }.Contains(ProductCode))
        //        throw new MediatorException("Invalid ProductCode", 1038,new List<ErrorItem>{new ErrorItem{Code = 1194,ParamPath = "ProductCode",ParamName = "ProductCode" } });
        //}
    }
}
