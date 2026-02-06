using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.In.Core.VerifyPayaAndSatnaRegister.Models
{
    public interface IResponseBody { }
    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
       
        public string Message { get; set; }
        
        public int RsCode { get; set; }

        public List<ErrorItem> ErrorList { get; set; }


        public static string Create(ResponseModel responseModel)
        {
            return new ResultModel
            {
                IsSuccess = responseModel.IsSuccess,
                Message = responseModel.Message,
                RsCode = responseModel.RsCode,
            }.ToJson();
        }
        public static string CreateUnSuccess(Message message)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode ==1 ,
                Message = message.FaMessage,
                RsCode = message.RsCode,
            }.ToJson();
        }
    }
}