using System.Collections.Generic;

namespace Mediator.Pichak.TransferCheque.SendSMS.Order.Models
{
    public class OutputRequest
    {
        public List<string> NationalId { get; set; }
        public string Message { get; set; }
        public string SmsType { get; set; }

        internal static OutputRequest Set(InputRequest inputRequest, string message, string smsType)
        {
            if (inputRequest?.Holder == null)
                return null;

            return new OutputRequest()
            {
                NationalId = new List<string> { inputRequest.Holder.IdCode },
                Message = message,
                SmsType = smsType
            };
        }
    }
}
