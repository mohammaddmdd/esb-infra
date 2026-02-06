using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.SendSms.SendSmsByNid.Result.Models
{
    public class SendSmsByQueueRequest
    {
        public string MessageBody { get; set; }
        public List<string> MobileNumbers { get; set; }
        public string SmsType { get; set; }

        public static SendSmsByQueueRequest Set(string messageBody,string smsType, List<string> mobileNumbers)
        {
            if(string.IsNullOrWhiteSpace(messageBody) || string.IsNullOrWhiteSpace(smsType) || mobileNumbers == null || !mobileNumbers.Any())
                return null;

            return new SendSmsByQueueRequest
            {
                MessageBody = messageBody,
                MobileNumbers = mobileNumbers,
                SmsType = smsType
            };
        }
    }
}
