using Mediator.Dgt.PodNotinou.ChangePrimaryProfiles.Models.InputRequestModel;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.ChangePrimaryProfiles.Models.OutputRequestModel
{
    internal class OutputPrimaryProfiles
    {
        [JsonProperty("primaryId", NullValueHandling = NullValueHandling.Ignore)]
        public string PrimaryId { get; set; }

        [JsonProperty("primaryIdType", NullValueHandling = NullValueHandling.Ignore)]
        public string PrimaryIdType { get; set; }

        [JsonProperty("secondaryRoles", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> SecondaryRoles { get; set; }

        public static OutputPrimaryProfiles Create(InputPrimaryProfiles data)
        {
            if (data == null)
                return null;

            return new OutputPrimaryProfiles
            {
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
                SecondaryRoles = data.SecondaryRoles
            };
        }
    }
}
