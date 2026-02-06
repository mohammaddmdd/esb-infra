using System.Collections.Generic;

namespace Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Order.Models
{
    public class InputRequestTest
    {
        public List<string> NationalId { get; set; }
        public string Message { get; set; }
        public string SmsType { get; set; }
    }
}
