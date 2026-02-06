using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.BasicFacilityInfo.Request.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]

        public string Type { get; set; }

    }

    public enum TypeEnum
    {
        loanresources = 1,
        economicalsection,
        lifeinsurancecompanyinfo,
        allconsumptionplacecodes,
        allexceptioncodes,
        allreasontypes,
        allisiceconomicalsections,
        allisiceconomicalbyloantypeandeconomical
    }
}