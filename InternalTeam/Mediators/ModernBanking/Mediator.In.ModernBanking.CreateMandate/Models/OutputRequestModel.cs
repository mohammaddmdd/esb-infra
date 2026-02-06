using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.CreateMandate.Models
{
    public class OutputRequest
    {
        public static byte[] GenerateRequestBody(InputRequestModel requestModel)
        {
            var RequestBody = new Dictionary<string, object>
                {
                   { "campaignUniqueNumber",long.Parse(requestModel.CampaignUniqueNumber)},
                   { "depositNumber",requestModel.DepositNumber},
                   { "clientRequestId",requestModel.ClientRequestId},
                };

            if (requestModel.Limitations != null && requestModel.Limitations.Any())
            {
                {
                    var limits = new List<OutputRequestLimitation>();
                    foreach (var limit in requestModel.Limitations)
                    {
                        if (!string.IsNullOrWhiteSpace(limit.Value))
                        {
                            limits.Add(new OutputRequestLimitation
                            {
                                Value = limit.Value,
                                ActionType =limit.ActionType,
                                PeriodType = limit.PeriodType,
                                ValueType = limit.ValueType
                            });
                        }
                        else
                        {
                            limits.Add(new OutputRequestLimitation
                            {
                                ActionType = limit.ActionType,
                                PeriodType = limit.PeriodType,
                                ValueType = limit.ValueType
                            });
                        }
                    }
                    RequestBody.Add("limitations", limits);
                }
            }
            return RequestBody.ToJson().ConvertToBytes();
        }
    }

    public class OutputRequestLimitation : OutputRequestLimitationWithoutValue
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Value { get; set; }
    }
    public class OutputRequestLimitationWithoutValue 
    {
        public byte? ActionType { get; set; }
        public byte? PeriodType { get; set; }
        public byte? ValueType { get; set; }
    }
}
