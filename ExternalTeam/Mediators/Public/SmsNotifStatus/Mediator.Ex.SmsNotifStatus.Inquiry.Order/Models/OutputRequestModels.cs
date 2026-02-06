using System.Linq;

namespace Mediator.Ex.SmsNotifStatus.Inquiry.Order.Models
{
    public class OutputRequest
    {
        public string MobileNumber { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            return new OutputRequest
            {
                MobileNumber = inputRequest.MobileNumbers.FirstOrDefault()
            };
        }
    }
}
