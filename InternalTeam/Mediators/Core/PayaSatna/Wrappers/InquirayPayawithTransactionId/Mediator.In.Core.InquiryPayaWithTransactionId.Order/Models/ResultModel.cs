using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Linq;

namespace Mediator.In.Core.InquiryPayaWithTransactionId.Order.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultDataModel ResultData { get; set; }


        public static string Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }
            if (response.IsSuccess)
            {
                return new ResultModel
                {
                    IsSuccess = response.IsSuccess,
                    Message = response.Message,
                    RsCode = response.RsCode,
                    ResultData = ResultDataModel.Create(response.ResultData?.FirstOrDefault())
                }.ToSafeJson();
            }
            else
                return new
                {
                    response.IsSuccess,
                    response.Message,
                    response.RsCode,
                }.ToSafeJson();

        }
    }
}
