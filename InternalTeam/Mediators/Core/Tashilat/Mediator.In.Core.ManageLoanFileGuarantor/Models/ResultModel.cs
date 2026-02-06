using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.ManageLoanFileGuarantor.Models
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ErrorItems ErrorList { get; set; }

        public static string Create(Message message,List<LoanFileGuarantorInfoVO> responseModel = null, string fileNumber = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(responseModel, fileNumber)
            }.ToJson();
        }

        private string CreateErrorResult(Message message, IEnumerable<string> errorMessages)
        {
            return new
            {
                IsSuccess = false,
                message.RsCode,
                Message = message.FaMessage,
                ErrorList = errorMessages.Select(errorMessage => new ErrorItem { Code = 0, Desc = errorMessage }).ToList()
            }.ToJson();
        }
    }
}
