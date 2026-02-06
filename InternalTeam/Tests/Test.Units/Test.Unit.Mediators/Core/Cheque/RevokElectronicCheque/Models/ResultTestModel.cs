using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Test.Unit.Mediators.Core.Cheque.RevokElectronicCheque.Models
{
    public class ResultTestModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataTestModel ResultData { get; set; }

        public static string Create(Message message, DispatcherMessage dispatcherMessage = null, otherValues response = null)
        {

            return new ResultTestModel()
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultDataTestModel.Create(dispatcherMessage, response)
            }.ToJson();
        }
    }
}
