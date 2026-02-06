using System.ComponentModel;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySync.Models
{
    public class InputRequestTest
    {
        public string TransactionId { get; set; }
    }

    public class PayOrderRequestTest
    {
        public long Amount { get; set; }
    }
}
