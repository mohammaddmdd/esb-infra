using Newtonsoft.Json;
using System.ComponentModel;
using Mediator.Pichak.OwnerChequeStatus.Models.ResponseModels;

namespace Mediator.Pichak.OwnerChequeStatus.Models.ResultModels
{
    public class ResultData
    {
        public string RequestTraceId { get; set; }

        [Description("اطلاعات مربوط به مشتری عهده چک")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultOwnersInfo> OwnersInfo { get; set; }

        [Description("مجموع مبالغ چک های در راه از شماره شبا مبدا")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public long? OnGoing { get; set; }

        [Description(" مجموع مبالغ چک های مسدود شده از شماره شبا مبدا")]
        public long? Blocked { get; set; }

        public static ResultData Set(string requestTraceId, Response response)
        {
            if (response == null) return null;

            return new ResultData
            {
                RequestTraceId = requestTraceId,
                OnGoing = response.OnGoing,
                Blocked = response.Blocked,
                OwnersInfo = response.OwnersInfo != null && response.OwnersInfo.Any() ? response.OwnersInfo?.Select(ResultOwnersInfo.Set).ToList() : null,
            };
        }

        public static ResultData Set(string requestTraceId)
        {
            if (string.IsNullOrWhiteSpace(requestTraceId))
                return null;

            return new ResultData
            {
                RequestTraceId = requestTraceId
            };
        }
    }
}
