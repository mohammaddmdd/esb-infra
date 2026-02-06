using Digital.Test.Unit.Mediators.Pod.Notinou.InsertProfileContacts.Models.InputRequestModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.InsertProfileContacts.Models.OutputRequesModel
{
    internal class OutputCommunications
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("ssoId")]
        public long? SsoId { get; set; }

        [JsonProperty("mobile")]
        public string Mobile { get; set; }

        public static OutputCommunications Create(InputTestCommunications data)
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
