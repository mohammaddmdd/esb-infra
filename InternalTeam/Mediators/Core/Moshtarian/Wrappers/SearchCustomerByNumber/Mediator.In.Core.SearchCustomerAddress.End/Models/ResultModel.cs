using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.SearchCustomerAddress.End.Models
{
    public interface IResponseBody { }
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultDataModel ResultData { get; set; }
        public static string Set(ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = responseModel.RsCode == 1,
                Message = responseModel.Message,
                RsCode = responseModel.RsCode,
                ResultData = ResultDataModel.Create(responseModel),
            }.ToJson();
        }
    }
}