using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.BillPaymentWithAccount
{
    public interface IRequestBody { }
    class ServiceInputModel: IRequestBody
    {
        public string BillId { get; set; }
        public string PaymentId { get; set; }
        public long Amount { get; set; }
        public string DepositNumber { get; set; }
        public string TerminalType { get; set; }
    }
}