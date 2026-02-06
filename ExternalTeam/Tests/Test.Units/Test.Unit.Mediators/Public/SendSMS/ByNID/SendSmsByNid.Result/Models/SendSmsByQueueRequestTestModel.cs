using System.Collections.Generic;

namespace Mediator.EX.SendSms.SendSmsByNid.Result.Models
{
    public class SendSmsByQueueRequestTest
    {
        public string MessageBody { get; set; }
        public List<string> MobileNumbers { get; set; }
        public string SmsType { get; set; }
    }
}
