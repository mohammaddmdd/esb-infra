using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.AddSanctionToIlcCreditService.Models
{
    public interface IResponseBody { }
    public class ResultModelTest : IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModelTest ResultData { get; set; }

        public static string Create(Message message, string sanctionserial = null)
        {
            return new ResultModelTest
            {

                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataModelTest.Create(sanctionserial)
            }.ToJson();
        }
    }
}