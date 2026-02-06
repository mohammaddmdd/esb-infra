
using System.Collections.Generic;

namespace Mediator.BTM.GetFilteredPayaTransactionList.Models
{
    public class InputRequest
    {
        public List<string> EndToEndIds { get; set; }
        public List<string> DestinationIbans { get; set; }
        public List<string> SourceIbans { get; set; }
        public List<string> ReferenceNumbers { get; set; }
        public List<string> TrackingNumbers { get; set; }
        public string FromAmount { get; set; }
        public string ToAmount { get; set; }
        public string TransferType { get; set; }

    }
}
