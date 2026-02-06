using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;

namespace Mediator.IpgApi.GeneralReverse.Bill.Result.Models
{
    public class BillPaymentTransaction: TransactionObject
    {
        public string ErrorCode { get; set; }

        public string Message { get; set; }

        public string SeqNumber { get; set; }

        public string ReferenceNumber { get; set; }

        public DateTime? TransDate { get; set; }

        public static BillPaymentTransaction Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;           

            var billTran= new BillPaymentTransaction
            {
                ErrorCode = inputRequest.RsCode.ToSafeString(),
                SeqNumber = inputRequest.ResultData?.SeqNumber?.ToSafeString(),
                ReferenceNumber = inputRequest.ResultData?.RefNumber?.ToSafeString(),
                Message = inputRequest.Message
            };

            if (DateTime.TryParse(inputRequest.ResultData?.TransDate, out var datetime))
                billTran.TransDate = datetime;

            return billTran;
        }
    }
}
