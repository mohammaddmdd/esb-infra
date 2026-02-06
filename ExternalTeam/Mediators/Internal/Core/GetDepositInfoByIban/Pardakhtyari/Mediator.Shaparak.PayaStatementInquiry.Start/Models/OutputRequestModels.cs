using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Shaparak.PayaStatementInquiry.Start.Models
{
    public class OutputRequest
    {
        public string DepositNumber { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public string ResultCount { get; set; }

        public string Currencies { get; set; } = "364";

        public string FirstIndex { get; set; }

        public string FromTime { get; set; } = "00:00:00";

        public string ToTime { get; set; } = "23:59:00";

        public static OutputRequest Create(InputRequest inputRequest,string fromDate, string toDate, string fromTime, string toTime)
        {
            return new OutputRequest
            {
                Currencies = "364",
                FirstIndex = (inputRequest.Offset.ToSafeLong() - 1).ToString(),
                ResultCount = inputRequest.PageSize,
                FromDate = fromDate,
                ToDate = toDate,
                FromTime = fromTime,
                ToTime = toTime
            };        
        }
    }
}
