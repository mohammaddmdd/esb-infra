using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;

namespace Mediator.In.Insurance.InquirySalesTransaction.Models
{
    public class ResultModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public async static Task<string> Set(ResponseModel responseModel, IRequestManager requestManager)
        {
            var message = await requestManager.GetResultMessageByRsCode(responseModel != null ? 1 : 1108);
            return new ResultModel
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = await ResultDataModel.Set(responseModel, requestManager)
            }.ToSafeJson();
        }
    }
}
