using Newtonsoft.Json;

namespace Mediator.Pichak.CancelCheque.Models
{
    public class OutputRequest
    {
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [JsonProperty("cancelDescription")]
        public string CancelDescription { get; set; }

        [JsonProperty("canceller")]
        public PichakCanceller Canceller { get; set; }

        [JsonProperty("cancellerAgent")]
        public PichakCancellerAgent CancellerAgent { get; set; }

        [JsonProperty("cancelDate")]
        public string CancelDate { get; set; }

        internal static OutputRequest Create(InputRequest requestModel)
        {
            return new OutputRequest()
            {
                SayadId = requestModel.SayadId,
                CancelDescription = requestModel.CancelDescription,
                CancelDate = requestModel.CancelDate,
                Canceller = PichakCanceller.Set(requestModel.Canceller),
                CancellerAgent = PichakCancellerAgent.Set(requestModel.CancellerAgent)
            };
        }
    }

    public class PichakCancellerBase
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("idCode")]
        public string IdCode { get; set; }

        [JsonProperty("idType")]
        public int IdType { get; set; }
    }

    public class PichakCanceller : PichakCancellerBase
    {
        internal static PichakCanceller Set(PureCanceller canceller)
        {
            if (canceller == null)
                return null;
            return new PichakCanceller()
            {
                ShahabId = canceller.ShahabId,
                IdCode = canceller.IdCode,
                IdType = canceller.IdType
            };
        }
    }

    public class PichakCancellerAgent : PichakCancellerBase
    {
        internal static PichakCancellerAgent Set(PureCancellerAgent cancellerAgent)
        {
            if (cancellerAgent == null)
                return null;
            return new PichakCancellerAgent()
            {
                ShahabId = cancellerAgent.ShahabId,
                IdCode = cancellerAgent.IdCode,
                IdType = cancellerAgent.IdType
            };
        }
    }
}
