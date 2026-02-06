using Digital.Test.Unit.Mediators.Pod.CorePlatform.CheckCommercialPodDeposit.Models.ResultModels;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.CheckCommercialPodDeposit.Models
{
    internal class ResultDataTest
    {
        public string ReferenceNumber { get; set; }

        public long? TotalCount { get; set; }

        public string Ott { get; set; }

        public ResultInnerResultTest Result { get; set; }

        public static ResultDataTest Create(ResponseTest response)
        {
            if (response == null)
                return null;

            return new ResultDataTest()
            {
                ReferenceNumber = response.ReferenceNumber,
                TotalCount = response.Count,
                Ott = response.Ott,
                Result = ResultInnerResultTest.Create(response.Result)
            };
        }
    }
}
