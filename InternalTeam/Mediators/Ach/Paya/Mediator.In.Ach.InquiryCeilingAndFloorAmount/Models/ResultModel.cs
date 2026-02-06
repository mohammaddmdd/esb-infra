using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Ach.InquiryCeilingAndFloorAmount.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultDataModel ResultData { get; set; }

        public static string Create(ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = responseModel.RS_CODE == 1,
                Message = responseModel.MESSAGE,
                RsCode = responseModel.RS_CODE,
                ResultData = ResultDataModel.Create(responseModel)
            }.ToJson();
        }
    }
    public class ResultDataModel
    {
        public decimal MinAmount { get; set; }
        public decimal MaxAmount { get; set; }
        public decimal BranchMaxAmount { get; set; }
        public static ResultDataModel Create (ResponseModel responseModel)
        {
            return new ResultDataModel
            {
                MinAmount = responseModel.MinAmount,
                MaxAmount = responseModel.MaxAmount, 
                BranchMaxAmount = responseModel.BranchMaxAmount
            }; 
        }
    }
}
