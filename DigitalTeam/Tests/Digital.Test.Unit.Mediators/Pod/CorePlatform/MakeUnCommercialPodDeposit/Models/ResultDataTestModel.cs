namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.MakeUnCommercialPodDeposit.Models
{
    internal class ResultDataTest
    {
        public string ReferenceNumber { get; set; }

        public long? TotalCount { get; set; }

        public string Ott { get; set; }

        public static ResultDataTest Create(ResponseTest response)
        {
            if (response == null)
                return null;

            return new ResultDataTest()
            {
                ReferenceNumber = response.ReferenceNumber,
                TotalCount = response.Count,
                Ott = response.Ott,
            };
        }
    }
}