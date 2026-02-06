using Newtonsoft.Json;

namespace Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiry.Models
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
