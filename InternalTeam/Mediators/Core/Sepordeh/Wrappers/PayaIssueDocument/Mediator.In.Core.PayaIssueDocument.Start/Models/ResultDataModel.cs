using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.PayaIssueDocument.Start.Models
{
    public class ResultDataModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public GetBillStructureResult ResultData { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                ResultData = responseModel.ResultData,
                IsSuccess = responseModel.IsSuccess,
                Message = responseModel.Message,
                RsCode = responseModel.RsCode,
            };
        }
    }
}


