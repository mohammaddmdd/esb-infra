using Mediator.Dgt.PodNotinou.UpdateProfileContacts.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.UpdateProfileContacts.Models.OutPutRequestModels
{
    internal class OutputRequestContactInfo
    {
        [JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
        public string Email { get; set; }

        [JsonProperty("ssoId", NullValueHandling = NullValueHandling.Ignore)]
        public long? SsoId { get; set; }

        [JsonProperty("mobile", NullValueHandling = NullValueHandling.Ignore)]
        public string Mobile { get; set; }

        public static OutputRequestContactInfo Create(InputContactInfo data)
        {
            if (data == null)
                return null;

            return new OutputRequestContactInfo()
            {
                Email = data.Email,
                SsoId = data.SsoId,
                Mobile = data.Mobile
            };

        }
    }
}
