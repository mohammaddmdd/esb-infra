using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Pichak.IssueCheque.Mock
{
    public interface IResponseModel
    {
        int RsCode { get; set; }
        bool IsSuccess { get; set; }
        string Message { get; set; }
    }

    public class ResponseMOdel : IResponseModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string BankCode { get; set; }
        public string SayadId { get; set; }
        public string RequestTraceId { get; set; }
        public static IResponseModel Set(Message message, string bankCode, string sayadId, string traceId)
        {
            if (message == null)
                return null;
            return new ResponseMOdel
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                BankCode = bankCode,
                SayadId = sayadId,
                RequestTraceId = traceId
            };
        }
    }
}
