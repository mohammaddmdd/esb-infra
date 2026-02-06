using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Chakad.NonPaymentWarrantInquiry.Models.SubModels
{
    public class SuccessResultData
    {
        public string SayadId { get; set; }

        public string SerialNo { get; set; }

        public string SeriesNo { get; set; }

        public string TraceId { get; set; }

        public List<ChainResult> Chain { get; set; }

        public static SuccessResultData Create(SuccessResponse response, string traceId)
        {
            if (response is null)
                return null;
            return new SuccessResultData
            {
                TraceId= traceId,
                SayadId = response.SayadId,
                SerialNo = response.SerialNo,
                SeriesNo = response.SeriesNo,
                Chain = response.Chain.AnyNotNull() ? response.Chain.Select(ChainResult.Create).ToList() : null
            };
        }
    }

    public class UnSuccessResultData
    {
        public string TraceId { get; set; }

        public static UnSuccessResultData Set(string traceId)
        {
            if (string.IsNullOrWhiteSpace(traceId))
                return null;
            return new UnSuccessResultData
            {
                TraceId = traceId,
            };
        }
    }
}
