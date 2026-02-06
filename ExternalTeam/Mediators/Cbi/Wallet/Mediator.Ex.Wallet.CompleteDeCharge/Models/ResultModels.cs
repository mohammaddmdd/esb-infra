using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Wallet.CompleteDeCharge.Models.SubModels;
using Message = ServiceBus.ApiGateway.Core.Business.Models.Message;

namespace Mediator.Ex.Wallet.CompleteDeCharge.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }        

        public List<ErrorItem> ErrorList { get; set; }

        internal static Result Set(Message message, List<DechargeWalletTransaction> response=null)
        {
            if (message is null)
                return null;

            return new Result
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage                
            };
        }
    }
}
