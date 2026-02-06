using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.ReceiveInstallmentPod.Inputs
{
    public class InputReceiveInstallmentPodDto
    {
        public string FileNumber { get; set; }

        public string GlEntity { get; set; }

        public string Type { get; set; }

        public long Amount { get; set; }

        public string EffectiveDate { get; set; }

        public List<string> AssuranceSerial { get; set; }

        public List<long> DeltaUsedCost { get; set; }

        public string TransactionId { get; set; }

        public string Location { get; set; }
    }
}