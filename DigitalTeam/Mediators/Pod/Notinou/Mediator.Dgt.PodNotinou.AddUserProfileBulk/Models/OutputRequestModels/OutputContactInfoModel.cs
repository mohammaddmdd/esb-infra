using Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.OutputRequestModels
{
    public class OutputContactInfo
    {
        [JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
        public string Email { get; set; }

        [JsonProperty("mobile", NullValueHandling = NullValueHandling.Ignore)]
        public string Mobile { get; set; }

        [JsonProperty("ssoId", NullValueHandling = NullValueHandling.Ignore)]
        public long? SsoId { get; set; }

        public static OutputContactInfo Create(InputContactInfo data)
        {
            if (data == null)
                return null;

            return new OutputContactInfo
            {
                Email = data.Email,
                Mobile = data.Mobile,
                SsoId = data.SsoId
            };
        }
    }
}
