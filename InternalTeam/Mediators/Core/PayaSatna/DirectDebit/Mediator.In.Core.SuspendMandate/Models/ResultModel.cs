using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;


namespace Mediator.In.Core.SuspendMandate.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
       
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static string Set(Message message, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = message.RsCode == 1 ? ResultData.Set(responseModel):null
            }.ToJson();
        }
    }
    public class ResultData
    {
        public string MandateRequestId { get; set; }
        public string SuspendReason { get; set; }
        public string State { get; set; }
        public static ResultData Set(ResponseModel responseModel)
        {
            return new ResultData
                 {
                     MandateRequestId = responseModel.MandateRequestId,
                     SuspendReason = responseModel.SuspendReasonDescription,
                     State = responseModel.State
                 };
        }
    }


}
