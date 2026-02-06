using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Models
{
    public class OutputRequest
    {
        [JsonProperty("personNin")]
        public string PersonNin { get; set; }

        [JsonProperty("dateOfBirthSun")]
        public long DateOfBirthSun { get; set; }

        [JsonProperty("apiUsername")]
        public string ApiUsername { get; set; }
        
        [JsonProperty("apiPassword")]
        public string ApiPassword { get; set; }

        [JsonProperty("keyhanUsername")]
        public string KeyhanUsername { get; set; }
        
        [JsonProperty("keyhanSerial")]
        public string KeyhanSerial { get; set; }

        public static OutputRequest Create(string apiUsername, string apiPassword, string keyhanUserId, string keyhanSerialKey, InputRequest inputRequest)
        {
            if (inputRequest is null) 
                return null;

            return new OutputRequest
            {
                ApiUsername = apiUsername,
                ApiPassword = apiPassword,
                KeyhanUsername = keyhanUserId,
                KeyhanSerial = keyhanSerialKey,
                PersonNin = inputRequest.PersonNin.ToSafeString(),
                DateOfBirthSun = inputRequest.DateOfBirthSun.ToSafeLong() 
            };
        }
    }
}
