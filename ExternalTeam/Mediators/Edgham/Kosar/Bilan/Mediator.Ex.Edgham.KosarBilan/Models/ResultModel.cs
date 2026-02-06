using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.Edgham.KosarBilan.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }

        internal static ResultModel SetSuccess(Message message, ResponseModel response, int bankCode)
        {
            return new ResultModel
            {
                IsSuccess = true,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.SetSuccess(response, bankCode)
            };
        }

        internal static ResultModel SetFailed(Message message, string uid, int bankCode)
        {
            return new ResultModel
            {
                IsSuccess = false,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultData.SetFailed(uid, bankCode)
            };
        }
    }
}
