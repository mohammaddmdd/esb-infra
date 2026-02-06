using Newtonsoft.Json;

namespace Mediator.Ex.Sso.SignPdf.Models
{
    public class OutputRequest
    {
        /// <summary>
        /// دیتا برای ساین
        /// </summary>
        [JsonProperty("data_to_be_signed")]
        public string DataToBeSigned { get; set; }


        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;
            return new OutputRequest
            {
                DataToBeSigned = inputRequest.SignedPdf,
            };
        }
    }
}
