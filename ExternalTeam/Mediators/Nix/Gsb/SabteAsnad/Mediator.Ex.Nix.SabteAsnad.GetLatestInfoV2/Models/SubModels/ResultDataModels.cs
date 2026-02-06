using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAsnad.GetLatestInfoV2.Models.SubModels
{
    public interface IResultData { }

    public class SuccessResultData : IResultData
    {
        public string No { get; set; }

        public string TraceId { get; set; }

        public CompanyResult TheCCompany { get; set; }

        public static SuccessResultData Set(Data data, string traceId)
        {
            if (data is null && string.IsNullOrWhiteSpace(traceId))
                return null;

            return new SuccessResultData
            {
                TraceId = traceId,
                No = data.Result?.Number,
                TheCCompany = CompanyResult.Set(data.Company),
            };
        }
    }

    public class UnSuccessResultData : IResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string No { get; set; }

        public string TraceId { get; set; }

        public static UnSuccessResultData Set(string traceId, Data data = null)
        {
            if (string.IsNullOrWhiteSpace(traceId))
                return null;

            return new UnSuccessResultData
            {
                No = !string.IsNullOrWhiteSpace(data?.Result?.Number) ? data.Result.Number : null,
                TraceId = traceId,
            };
        }
    }
}
