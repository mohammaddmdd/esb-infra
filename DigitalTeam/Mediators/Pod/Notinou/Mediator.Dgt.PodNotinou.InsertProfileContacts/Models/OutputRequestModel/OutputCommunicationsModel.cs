using Mediator.Dgt.PodNotinou.InsertProfileContacts.Models.InputRequestModel;
using Newtonsoft.Json;
namespace Mediator.Dgt.PodNotinou.InsertProfileContacts.Models.OutputRequestModel
{
    internal class OutputCommunications
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("ssoId")]
        public long? SsoId { get; set; }

        [JsonProperty("mobile")]
        public string Mobile { get; set; }

        public static OutputCommunications Create(InputCommunications data)
        {
            if (data == null)
                return null;

            return new OutputCommunications
            {
                Email = data.Email,
                Mobile = data.Mobile,
                SsoId = data.SsoId,
            };
        }
    }
}
