using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfoV2.Models.SubModels
{
    public interface IResultData { }

    public class SuccessResultData : IResultData
    {
        public string No { get; set; }
        public CompanyResult TheCCompany { get; set; }

        public static SuccessResultData Set(Data data)
        {
            if (data is null)
                return null;

            return new SuccessResultData
            {
                No = data.Result?.Number,
                TheCCompany = CompanyResult.Set(data.Company),
            };
        }
    }

    public class UnSuccessResultData : IResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string No { get; set; }

        public static UnSuccessResultData Set(Data data = null)
        {

            return new UnSuccessResultData
            {
                No = !string.IsNullOrWhiteSpace(data?.Result?.Number) ? data.Result.Number : null,
            };
        }
    }
}
