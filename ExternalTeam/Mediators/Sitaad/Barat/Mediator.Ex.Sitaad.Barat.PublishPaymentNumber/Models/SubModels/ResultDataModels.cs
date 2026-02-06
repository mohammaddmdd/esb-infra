using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Barat.PublishPaymentNumber.Models.SubModels
{
    public class ResultData
    {
        public string RequestId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long? Tpn { get; set; }

        public string State { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TaxAmount { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DraftId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ResCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string OprDescr { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CLientName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string EnClientName { get; set; }

        public static ResultData Create(Info info)
        {
            if (info is null)
                return null;

            return new ResultData
            {
                Tpn = info.Tpn,
                State = info.State,
                DraftId = info.DraftId,
                ResCode = info.ResCode,
                OprDescr = info.OprDescr,   
                TaxAmount = info.TaxAmount,
                RequestId = info.RequestId,
                CLientName = info.CLientName,
                EnClientName = info.EnClientName,
            };
        }
    }
}
