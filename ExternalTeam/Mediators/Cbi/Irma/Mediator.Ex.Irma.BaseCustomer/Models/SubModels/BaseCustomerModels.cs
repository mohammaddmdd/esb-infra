using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Irma.BaseCustomer.Models.SubModels
{
    public class BaseCustomerInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Operation { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Id { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:256)=>1114")]
        public string Name { get; set; }

        public long? ParentCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsDeleted { get; set; }

        public int? Type { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(:32)=>1114")]
        public string Code { get; set; }

        public string OMSID { get; set; }

        public int? SMSRuleId { get; set; }

        public string SendingStartTime { get; set; }

        public string SendingEndingTime { get; set; }
    }

    public class BaseCustomerOutput
    {
        [JsonProperty("__$operation")]
        public int Operation { get; set; }

        public long Id { get; set; }

        public string Name { get; set; }

        public long? ParentCode { get; set; }

        public bool IsDeleted { get; set; }

        public int? Type { get; set; }

        public string Code { get; set; }

        public string OMSID { get; set; }

        public int? SMSRuleId { get; set; }

        public string SendingStartTime { get; set; }

        public string SendingEndingTime { get; set; }

        public static BaseCustomerOutput Set(BaseCustomerInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new BaseCustomerOutput
            {
                Operation = inputRequest.Operation,
                Id = inputRequest.Id,
                Name = inputRequest.Name,
                ParentCode = inputRequest.ParentCode.GetValueOrDefault(),
                IsDeleted = inputRequest.IsDeleted,
                Type = inputRequest.Type.GetValueOrDefault(),
                Code = inputRequest.Code,
                OMSID = inputRequest.OMSID,
                SMSRuleId = inputRequest.SMSRuleId.GetValueOrDefault(),
                SendingStartTime = inputRequest.SendingStartTime,
                SendingEndingTime = inputRequest.SendingEndingTime
            };
        }
    }
}
