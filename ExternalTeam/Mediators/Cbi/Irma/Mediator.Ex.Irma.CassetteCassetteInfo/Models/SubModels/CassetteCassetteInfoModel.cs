using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Irma.CassetteCassetteInfo.Models.SubModels
{
    public class CassetteCassetteInfoInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Id { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long AgentUnitNumber { get; set; }

        public bool? ActiveCassetteNumber1 { get; set; }

        public bool? ActiveCassetteNumber2 { get; set; }

        public bool? ActiveCassetteNumber3 { get; set; }

        public bool? ActiveCassetteNumber4 { get; set; }

        public bool? ActiveCassetteNumber5 { get; set; }

        public bool? ActiveCassetteNumber6 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:18)=>1114")]
        public decimal MinimumAmount { get; set; }

        public bool? IsSMSSent { get; set; }

        public bool? IsCassetteSMSSent { get; set; }
    }

    public class CassetteCassetteInfoOutput
    {
        [JsonProperty("__$operation")]
        public int Operation { get; set; }

        public long Id { get; set; }

        public long AgentUnitNumber { get; set; }

        public bool? ActiveCassetteNumber1 { get; set; }

        public bool? ActiveCassetteNumber2 { get; set; }

        public bool? ActiveCassetteNumber3 { get; set; }

        public bool? ActiveCassetteNumber4 { get; set; }

        public bool? ActiveCassetteNumber5 { get; set; }

        public bool? ActiveCassetteNumber6 { get; set; }

        public decimal MinimumAmount { get; set; }

        public bool? IsSMSSent { get; set; }

        public bool? IsCassetteSMSSent { get; set; }

        public static CassetteCassetteInfoOutput Set(CassetteCassetteInfoInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new CassetteCassetteInfoOutput
            {
                Operation = inputRequest.Operation,
                Id = inputRequest.Id,
                AgentUnitNumber = inputRequest.AgentUnitNumber,
                ActiveCassetteNumber1 = inputRequest.ActiveCassetteNumber1 ?? true,
                ActiveCassetteNumber2 = inputRequest.ActiveCassetteNumber2 ?? true,
                ActiveCassetteNumber3 = inputRequest.ActiveCassetteNumber3 ?? true,
                ActiveCassetteNumber4 = inputRequest.ActiveCassetteNumber4 ?? true,
                ActiveCassetteNumber5 = inputRequest.ActiveCassetteNumber5 ?? false,
                ActiveCassetteNumber6 = inputRequest.ActiveCassetteNumber6 ?? false,
                MinimumAmount = inputRequest.MinimumAmount,
                IsSMSSent = inputRequest.IsSMSSent,
                IsCassetteSMSSent = inputRequest.IsCassetteSMSSent,
            };
        }
    }
}
