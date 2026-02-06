using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.Ach.TransferPaya.Models
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public object ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static string Set(NewPayaResponseModel responseModels = null)
        {
            return new ResultModel
            {
                IsSuccess = responseModels.IsSuccess,
                Message = responseModels.Message,
                RsCode = responseModels.RsCode,
                ResultData = responseModels.ResultData,
            }.ToJson();
        }
    }
}
