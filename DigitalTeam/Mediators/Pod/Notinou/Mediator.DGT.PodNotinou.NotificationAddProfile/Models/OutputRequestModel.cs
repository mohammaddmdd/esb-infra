using Mediator.DGT.PodNotinou.NotificationAddProfile.Models.OutputRequestModel;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.DGT.PodNotinou.NotificationAddProfile.Models
{
    public class OutputRequest
    {
        //[JsonProperty("events", NullValueHandling = NullValueHandling.Ignore)]
        //public List<OutputEvent> Events { get; set; }
        //[JsonProperty("extraInfo", NullValueHandling = NullValueHandling.Ignore)]
        //public List<OutputExtraInfo> ExtraInfo { get; set; }
        [JsonProperty("owner", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Owner { get; set; }

        [JsonProperty("primaryId", NullValueHandling = NullValueHandling.Ignore)]
        public string PrimaryId { get; set; }

        [JsonProperty("primaryIdType", NullValueHandling = NullValueHandling.Ignore)]
        public string PrimaryIdType { get; set; }

        [JsonProperty("email", NullValueHandling = NullValueHandling.Ignore)]
        public string Email { get; set; }

        [JsonProperty("mobile", NullValueHandling = NullValueHandling.Ignore)]
        public string Mobile { get; set; }

        [JsonProperty("ssoId",NullValueHandling = NullValueHandling.Ignore)]
        public long? SsoId { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest,ILogger logger)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                Email = inputRequest.Email,
                Mobile = inputRequest.Mobile,
                Owner = inputRequest.Owner.HasValue ? inputRequest.Owner : null,
                PrimaryId = inputRequest.PrimaryId,
                PrimaryIdType = inputRequest.PrimaryIdType,
                SsoId = inputRequest.SsoId,
                //Events = OutputEvent.Create(inputRequest.Events, logger),
                //ExtraInfo = OutputExtraInfo.Create(inputRequest.ExtraInfo, logger)
            };
        }
    }
}



