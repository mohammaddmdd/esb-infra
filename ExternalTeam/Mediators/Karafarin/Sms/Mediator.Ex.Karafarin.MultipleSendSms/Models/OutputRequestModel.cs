using System.Collections.Generic;
using Mediator.Ex.Karafarin.MultipleSendSms.Models.SubModels;
using Newtonsoft.Json;
using System.Linq;

namespace Mediator.Ex.Karafarin.MultipleSendSms.Models
{
    public class OutputRequest
    {
        [JsonProperty("ownerName")]
        public string OwnerName { get; set; }

        [JsonProperty("smsList")]
        public List<SmsOutputRequest> SmsList { get; set; }
        public static OutputRequest Create(InputRequest inputRequest, string ownerName, long id)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                OwnerName = ownerName,
                SmsList = new List<SmsOutputRequest> { SmsOutputRequest.Create(inputRequest.MobileNumbers.FirstOrDefault(), inputRequest.MessageBody, id) }
            };
        }
    }
}
