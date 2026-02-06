using Mediator.Dgt.PodNotinou.UpdateProfileInfo.Models.InputRequestModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.UpdateProfileInfo.Models.OutputRequestModels
{
    internal class OutputCustomerProfileUpdateRequest
    {
        [JsonProperty("roles", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Roles { get; set; }

        public static OutputCustomerProfileUpdateRequest Create(InputCustomerProfileUpdateRequest data)
        {
            if (data == null)
                return null;

            return new OutputCustomerProfileUpdateRequest
            {
                Roles = data.Roles
            };
        }
    }
}
