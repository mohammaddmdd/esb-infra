using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Edgham.ChangeKosarPin1Card.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }


        public static string Set(ResponseModel responseModel, Message message)
        {
            if (message == null) return null;

            return new ResultModel
            {
                IsSuccess = message.RsCode == (int) ResultCodeType.SuccessResult,
                Message = !string.IsNullOrEmpty(responseModel?.Message) ? responseModel.Message : message.FaMessage,
                RsCode = message.RsCode
            }.ToSafeJson();
        }
    }


    public class ResultData
    {
        public string CVV2 { get; set; }
        public string ExpireDate { get; set; }
    }
}