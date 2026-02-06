using Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileContacts.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.UpdateProfileContacts.Models.OutPutRequestModels
{
    internal class OutputRequestContactInfoTest
    {
        [JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
        public string Email { get; set; }

        [JsonProperty("ssoId", NullValueHandling = NullValueHandling.Ignore)]
        public long? SsoId { get; set; }

        [JsonProperty("mobile", NullValueHandling = NullValueHandling.Ignore)]
        public string Mobile { get; set; }

        public static OutputRequestContactInfoTest Create(InputContactInfoTest data)
        {
            if (data == null)
                return null;

            return new OutputRequestContactInfoTest()
            {
                Email = data.Email,
                SsoId = data.SsoId,
                Mobile = data.Mobile
            };

        }
    }
}
