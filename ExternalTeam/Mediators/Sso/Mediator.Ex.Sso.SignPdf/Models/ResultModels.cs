using Mediator.Ex.Sso.SignPdf.Models.SubModels;
using Mediator.Ex.Sso.SignPdf.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.Sso.SignPdf.Models
{
    public interface IResponseBody { }

    public class Result : IResponseBody
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultDataModel ResultData { get; set; }

        public static Result Create(Message message, Response response)
        {
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(response)
            };
        }
    }

    public class BankSignResult
    {
        public string DataToBeSigned { get; set; }
        public static BankSignResult Create(string dataToBeSigned)
        {
            return new BankSignResult { DataToBeSigned = dataToBeSigned };
        }
    }
}
