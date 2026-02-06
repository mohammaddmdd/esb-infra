using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.In.InquiryIbanCbi.Result
{
    public class ExtraInternalResponseModel
    {
        public string AccountStatus { get; set; }
        public bool? PaymentCodeValid { get; set; }

        internal static ExtraInternalResponseModel Set(DispatcherMessage dispatcherMessage)
        {
            return new ExtraInternalResponseModel()
            {
                AccountStatus = dispatcherMessage.GetExtraValue<string>("AccountStatus"),
                PaymentCodeValid = dispatcherMessage.GetExtraValue<bool?>("PaymentCodeValid")
            };
        }
    }
}
