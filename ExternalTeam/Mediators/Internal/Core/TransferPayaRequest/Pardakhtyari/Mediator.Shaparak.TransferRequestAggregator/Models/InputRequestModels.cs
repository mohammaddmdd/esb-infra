using Mediator.Shaparak.TransferRequestAggregator.Models.SubModels;
using System.Collections.Generic;

namespace Mediator.Shaparak.TransferRequestAggregator.Models
{
    public class InputRequest
    {
        public int status { get; set; }

        public string trackingNumber { get; set; }

        public string transactionId { get; set; } = "";

        public long registrationDate { get; set; }

        public List<Error> errors { get; set; }
    }
}
