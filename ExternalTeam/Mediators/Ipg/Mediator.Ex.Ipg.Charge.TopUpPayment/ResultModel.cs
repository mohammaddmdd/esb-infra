using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.Ipg.Charge.TopUpPayment
{
    public class ResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultData ResultData { get; set; }

        internal static ResultModel Set(Message message, ChargeTopupPaymentResult result)
        {
            if (result == null)
                return null;
            return new ResultModel()
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.RsCode != 1 && !string.IsNullOrWhiteSpace(result.Message) ? result.Message : message.FaMessage,
                ResultData = ResultData.Set(result)
            };
        }
    }

    public class ResultData
    {
        public string SeqNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public string TransDate { get; set; }
        public string UnqReferenceNumber { get; set; }

        internal static ResultData Set(ChargeTopupPaymentResult result)
        {
            if (result == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = result.RefrenceNumber ?? string.Empty,
                SeqNumber = result.SeqNumber ?? string.Empty,
                TransDate = result.TransDate ?? string.Empty,
                UnqReferenceNumber = result.ResultData ?? string.Empty
            };
        }
    }
}
