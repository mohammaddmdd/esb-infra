using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.QoveGhazaeiye.ClearanceInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("CallerOrgTypeCode")]
        public string CallerOrgTypeCode { get; set; }

        [JsonProperty("CallerNationalCode")]
        public string CallerNationalCode { get; set; }

        [JsonProperty("CallerPostTitle")]
        public string CallerPostTitle { get; set; }

        [JsonProperty("IssueDate")]
        public string IssueDate { get; set; }

        [JsonProperty("No")]
        public string No { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string callerOrgTypeCode)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                CallerNationalCode = inputRequest.CallerNationalCode,
                CallerOrgTypeCode = callerOrgTypeCode,
                CallerPostTitle = inputRequest.CallerPostTitle,
                IssueDate = inputRequest.IssueDate,
                No = inputRequest.No,
            };
        }
    }
}
