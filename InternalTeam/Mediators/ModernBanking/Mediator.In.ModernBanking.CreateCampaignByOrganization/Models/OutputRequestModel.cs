using Google.Protobuf.Collections;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.CreateCampaignByOrganization.Models
{
    public class OutputRequest
    {
        public static byte[] GenerateRequestBody(InputRequestModel requestModel)
        {
            var RequestBody = new Dictionary<string, object>()
            {
                { "name", requestModel.Name }
            };

            if (!string.IsNullOrWhiteSpace(requestModel.ExpireDate))
                RequestBody.Add("expireDate", requestModel.ExpireDate.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd hh:mm:ss", "yyyy-MM-ddTHH:mm:ssZ"));

            if (!string.IsNullOrWhiteSpace(requestModel.Description))
                RequestBody.Add("description", requestModel.Description);

            if (requestModel.Deposits != null && requestModel.Deposits.Any())
            {
                RequestBody.Add("deposits", requestModel.Deposits);
            }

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
                                Value = limit.Value.ToSafeDouble(),
                                ActionType = limit.ActionType.ToSafeInt(),
                                PeriodType = limit.PeriodType.ToSafeInt(),
                                ValueType = limit.ValueType.ToSafeInt()
                            });
                        }
                        else
                        {
                            limits.Add(new OutputRequestLimitation
                            {
                                ActionType = limit.ActionType.ToSafeInt(),
                                PeriodType = limit.PeriodType.ToSafeInt(),
                                ValueType = limit.ValueType.ToSafeInt()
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
        public double Value { get; set; }
    }
    public class OutputRequestLimitationWithoutValue
    {
        public int ActionType { get; set; }
        public int PeriodType { get; set; }
        public int ValueType { get; set; }
    }
}