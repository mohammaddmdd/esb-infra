using Mediator.Dgt.Pod.CorePlatform.CheckCommercialPodDeposit.Models.ResultModels;

namespace Mediator.Dgt.Pod.CorePlatform.CheckCommercialPodDeposit.Models
{
    internal class ResultData
    {
        public string ReferenceNumber { get; set; }

        public long? TotalCount { get; set; }

        public string Ott { get; set; }

        public ResultInnerResult Result { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                ReferenceNumber = response.ReferenceNumber,
                TotalCount = response.Count,
                Ott = response.Ott,
                Result = ResultInnerResult.Create(response.Result)
            };
        }
    }
}
