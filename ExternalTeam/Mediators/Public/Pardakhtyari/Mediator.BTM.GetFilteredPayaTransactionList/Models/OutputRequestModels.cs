using System;
using System.Linq;
using System.Collections.Generic;

namespace Mediator.BTM.GetFilteredPayaTransactionList.Models
{
    public class OutputRequest
    {
        public string RequestId { get; set; }
        public List<string> ReferenceNumbers { get; set; }
        public List<string> SourceIbans { get; set; }
        public List<string> TrackingNumbers { get; set; }
        public List<string> DestinationIbans { get; set; }
        public List<string> EndToEndIds { get; set; }
        public string FromAmount { get; set; }
        public string ToAmount { get; set; }
        public DateTime? FromRegistrationDate { get; set; }
        public DateTime? ToRegistrationDate { get; set; }
        public DateTime? FromTransferDate { get; set; }
        public DateTime? ToTransferDate { get; set; }
        public string TransferType { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string requestId,DateTime? fromRegistrationDate, DateTime? toRegistrationDate, DateTime? fromTransferDate, DateTime? toTransferDate)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(requestId))
                return null;
            return new OutputRequest
            {
                RequestId = requestId,
                ReferenceNumbers = inputRequest.ReferenceNumbers.Where(x => !string.IsNullOrEmpty(x)).ToList(),
                SourceIbans = inputRequest.SourceIbans.Where(x => !string.IsNullOrEmpty(x)).ToList(),
                TrackingNumbers = inputRequest.TrackingNumbers.Where(x => !string.IsNullOrEmpty(x)).ToList(),
                DestinationIbans = inputRequest.DestinationIbans.Where(x => !string.IsNullOrEmpty(x)).ToList(),
                EndToEndIds = inputRequest.EndToEndIds.Where(x => !string.IsNullOrEmpty(x)).ToList(),
                FromAmount = inputRequest.FromAmount,
                ToAmount = inputRequest.ToAmount,
                FromRegistrationDate = fromRegistrationDate,
                ToRegistrationDate = toRegistrationDate,
                FromTransferDate = fromTransferDate,
                ToTransferDate = toTransferDate,
                TransferType = inputRequest.TransferType

            };
        }
    }
}
