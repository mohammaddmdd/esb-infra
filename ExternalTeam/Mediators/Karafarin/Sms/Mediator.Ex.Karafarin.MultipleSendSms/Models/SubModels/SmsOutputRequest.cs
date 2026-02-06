using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Karafarin.MultipleSendSms.Models.SubModels
{
    public class SmsOutputRequest
    {
        [JsonProperty("cellPhone")]
        public string CellPhone { get; set; }

        [JsonProperty("id")]
        public long Id { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        public static SmsOutputRequest Create(string mobileNum,string msg,long id)
        {
            return new SmsOutputRequest
            {
                Message = msg,
                Id = id,
                CellPhone = mobileNum
            };
        }
    }
}
