using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupSatnaDetails.Models
{
    public interface IResponseBody { }

    public class ResultModelTest : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModelTest ResultData { get; set; }
    }
}
