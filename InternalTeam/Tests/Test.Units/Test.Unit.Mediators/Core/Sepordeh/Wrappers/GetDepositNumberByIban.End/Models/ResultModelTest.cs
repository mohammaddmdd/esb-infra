using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Test.Unit.Mediators.Core.Sepordeh.Wrappers.GetDepositNumberByIban.End.Models
{
    public interface IResponseBody { }

    public class ResultModelTest : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModelTest ResultData { get; set; }

        public static string Create(ResponseModelTest responseModel)
        {
            return new ResultModelTest
            {
                IsSuccess = responseModel.IsSuccess,
                Message = responseModel.Message,
                RsCode = responseModel.RsCode,
                ResultData = ResultDataModelTest.Create(responseModel)
            }.ToJson();
        }
    }
}
