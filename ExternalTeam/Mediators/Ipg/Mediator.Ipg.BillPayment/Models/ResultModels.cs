using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ipg.BillPayment.Models
{
    public interface IResult
    {
        int RsCode { get; set; }
        bool IsSuccess { get; set; }
        string Message { get; set; }
    }

    public class Result : IResult
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public long SeqNumber { get; set; }
        public long RefrenceNumber { get; set; }
        public string TransDate { get; set; }

        internal static Result Set(Message message, BillPaymentActionResult response)
        {
            if (response == null)
                return null;

            return new Result
            {
                IsSuccess=response.IsSuccess,
                RsCode=message.RsCode,
                Message = message.FaMessage,
                SeqNumber = response.SeqNumber,
                RefrenceNumber = response.RefrenceNumber,
                TransDate = response.TransDate
            };
        }
    }
}
