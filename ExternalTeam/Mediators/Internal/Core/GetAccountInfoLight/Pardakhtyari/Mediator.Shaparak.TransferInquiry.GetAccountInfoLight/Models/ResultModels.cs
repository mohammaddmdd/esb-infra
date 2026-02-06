using Mediator.Shaparak.TransferInquiry.GetAccountInfoLight.Models.SubModels;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Shaparak.TransferInquiry.GetAccountInfoLight.Models
{
    public class UnsuccessResult
    {
        [JsonProperty("errors")]
        public List<Error> Errors { get; set; }
        public static UnsuccessResult Create(List<Error> errors)
        {
            return new UnsuccessResult
            {
                Errors = errors
            };
        }
    }
}
