using AutoMapper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.PaymentFacilityInstallment.End.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultData ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static string Create(ResultIssueDocument coreResult)
        {
            return  new ResultModel()
            {
                IsSuccess = coreResult.RsCode == 1,
                Message = coreResult.Message,
                RsCode = coreResult.RsCode,
                ResultData = ResultData.Create(coreResult)
            }.ToJson();
        }
    }
}
