using Mediator.Ex.Sitaad.SabteAhval.DeathInquiryUpload.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.DeathInquiryUpload.Models
{
    public class OutputRequest
    {        
        [JsonProperty("string")]
        public string UserName { get; set; }

        [JsonProperty("string0")]
        public string Password { get; set; }

        [JsonProperty("transferInfo")]
        public TransferInfo TransferInfo { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string userName, string password)
        {
            if (inputRequest is null) return null;

            return new OutputRequest
            {
                UserName = userName,
                Password = password,
                TransferInfo = TransferInfo.Create(inputRequest)
            };
        }
    }
}
