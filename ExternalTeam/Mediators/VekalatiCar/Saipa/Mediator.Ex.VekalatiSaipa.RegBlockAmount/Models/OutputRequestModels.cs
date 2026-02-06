using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.VekalatiSaipa.RegBlockAmount.Models
{
    public class OutputRequest
    {
        public string NationalId { get; set; }

        public long BlockedAmount { get; set; }

        public string BlockDate { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {            
            return new OutputRequest
            {
                BlockDate=new PersianDateTimeHelper(inputRequest.DateTime.SplitString("T")[0].ToDateTimeWithFormatUnsafe("yyyy-MM-dd")).ToString("yyyy/MM/dd"),
                BlockedAmount = inputRequest.Price.SplitString(".")[0].ToSafeLong(),
                NationalId=inputRequest.NationalCode
            };
        }
    }
}
