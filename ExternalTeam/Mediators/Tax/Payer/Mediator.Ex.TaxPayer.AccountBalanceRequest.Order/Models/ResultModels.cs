using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.TaxPayer.AccountBalanceRequest.Order.Models
{
    public class Result
    {
        public int messageId { get; set; }

        public string message { get; set; }

        public List<string> dtl { get; set; }

        public static Result Create(Message message)
        {
            if (message is null)
                return null;

            return new Result
            {
                messageId = message.RsCode,
                message = message.FaMessage,
                dtl = new List<string>()
            };
        }
    }
}
