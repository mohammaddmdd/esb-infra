using System.Collections.Generic;
using System.Linq;

namespace Mediator.Shaparak.PayaTransferInquiry.Start.Models
{
    internal class OutputRequest

    {
        public List<string> EndToEndIds { get; set; }
        public List<string> DestinationIbans { get; set; }
        public List<string> SourceIbans { get; set; }
        public List<string> ReferenceNumbers { get; set; }
        public List<string> TrackingNumbers { get; set; }
        public string FromAmount { get; set; }
        public string ToAmount { get; set; }
        public string TransferType { get; set; }
        public string MaxResult { get; set; }
        public string Status { get; set; }
        public static OutputRequest Create(InputRequest inputRequest, string maxResult)
        {
            return new OutputRequest
            {
                MaxResult = maxResult,
                SourceIbans = inputRequest?.SourceIbans?.Where(si => !string.IsNullOrWhiteSpace(si)).ToList() ?? new List<string>(),
                EndToEndIds = inputRequest?.TransactionIds?.Where(ti => !string.IsNullOrWhiteSpace(ti)).ToList() ?? new List<string>(),
                DestinationIbans = inputRequest?.DestinationIbans?.Where(di => !string.IsNullOrWhiteSpace(di)).ToList() ?? new List<string>(),
                ReferenceNumbers = inputRequest?.ReferenceNumbers?.Where(r => !string.IsNullOrWhiteSpace(r)).ToList() ?? new List<string>(),
                TrackingNumbers = inputRequest?.TrackingNumbers?.Where(t => !string.IsNullOrWhiteSpace(t)).ToList() ?? new List<string>(),
                Status = inputRequest?.Status,
                FromAmount = inputRequest?.FromAmount,
                ToAmount = inputRequest?.ToAmount,
                TransferType = inputRequest?.TransferType
            };
        }
    }
}
