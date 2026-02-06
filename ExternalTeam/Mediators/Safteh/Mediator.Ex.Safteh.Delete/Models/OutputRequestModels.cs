using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.Delete.Models
{
    public class OutputRequest
    {
        [JsonProperty("pdf_issue_signed")]
        public string PdfIssueSigned { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                PdfIssueSigned = inputRequest.PdfIssueSigned
            };
        }
    }
}