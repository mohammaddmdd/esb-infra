using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.InquiryLoanFileNumber.Models
{
    public class ResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static string Set(Message message, ResultData resultData = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ResultData = ResultData.Set(resultData)
            }.ToJson();
        }
    }

    public class ResultData
    {
        public string FileNumber { get; set; }
        public string TransactionNumber { get; set; }
        public static ResultData Set(ResultData resultData)
        {
            return resultData == null
                ? null
                : new ResultData
                {
                    FileNumber = resultData.FileNumber,
                    TransactionNumber = resultData.TransactionNumber
                };
        }
    }
}
