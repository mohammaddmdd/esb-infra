using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.WithdrawIssue.End.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static string Create(IssueDocumentResponseModel responseModel)
        {
            var resultModel = new ResultModel
            {
                IsSuccess = responseModel.IsSuccess,
                Message = responseModel.Message,
                RsCode = responseModel.RsCode
            };

            if (responseModel.IsSuccess)
            {
                resultModel.ResultData = ResultDataModel.Create(responseModel);
            }

            return resultModel.ToSafeJson();
        }
    }
}
