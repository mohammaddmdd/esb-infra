using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;

namespace Mediator.IpgApi.GeneralReverse.ChargeCard.Result.Models
{
    
    public class ChargeCardTransaction : TransactionObject
    {
        public string ErrorCode { get; set; }

        public string Message { get; set; }

        public string SeqNumber { get; set; }

        public string ReferenceNumber { get; set; }

        public DateTime? TransDate { get; set; }

        public static ChargeCardTransaction Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            var chargeTran = new ChargeCardTransaction
            {
                ErrorCode = inputRequest.RsCode.ToSafeString(),
                SeqNumber = inputRequest.ResultData?.SeqNumber?.ToSafeString(),
                ReferenceNumber = inputRequest.ResultData?.RefNumber?.ToSafeString(),
                Message = inputRequest.Message
            };

            if (DateTime.TryParse(inputRequest.ResultData?.TransDate, out var datetime))
                chargeTran.TransDate = datetime;

            return chargeTran;
        }
    }
}
