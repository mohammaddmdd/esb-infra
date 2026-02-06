using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.In.Core.GetLoanListForRefah.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public List<ResultData> ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static string Create(Message message, InputRequestModel inputRequestModel,List<SearchLoanFileVO> searchLoanFiles = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(searchLoanFiles,inputRequestModel)
            }.ToJson();
        }
    }
}
