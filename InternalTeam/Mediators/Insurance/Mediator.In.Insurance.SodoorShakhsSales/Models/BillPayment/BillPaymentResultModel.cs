using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Insurance.SodoorShakhsSales.Models
{

    public class BillPaymentResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public long SeqNumber { get; set; }
        public long RefrenceNumber { get; set; }
        public string TransDate { get; set; }

        internal static string Set(BillPaymentResultModel response)
        {
            return new ResultModel
            {
                IsSuccess = response.IsSuccess,
                Message = response.Message,
                RsCode = response.RsCode
            }.ToJson();
        }
    }
}