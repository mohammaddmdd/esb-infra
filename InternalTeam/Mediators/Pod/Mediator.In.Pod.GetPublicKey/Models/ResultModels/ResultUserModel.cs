using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Pod.GetPublicKey.Models.ResponseModels
{
    public class ResultUser
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UserName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FirstName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LastName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Id { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Picture { get; set; }

        public static ResultUser Create(ResponseUser item)
        {
            if (item == null)
                return null;

            return new ResultUser()
            {
                UserName = item.PreferredUsername,
                FirstName = item.GivenName,
                LastName = item.FamilyName,
                Id = item.Id,
                Picture = item.Picture
            };

        }
    }
}
