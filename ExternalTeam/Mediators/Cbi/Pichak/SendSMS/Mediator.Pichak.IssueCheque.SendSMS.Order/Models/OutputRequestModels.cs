using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Pichak.IssueCheque.SendSMS.Order.Models
{
    public class OutputRequest
    {
        public List<string> NationalId { get; set; }
        public string Message { get; set; }
        public string SmsType { get; set; }

        internal static OutputRequest Set(InputRequest inputRequest, string message, string smsType)
        {
            if (inputRequest?.AccountOwners == null)
                return null;

            return new OutputRequest()
            {
                NationalId = inputRequest.AccountOwners.Select(a => a.IdCode).ToList(),
                Message = message,
                SmsType = smsType
            };
        }
    }
}
