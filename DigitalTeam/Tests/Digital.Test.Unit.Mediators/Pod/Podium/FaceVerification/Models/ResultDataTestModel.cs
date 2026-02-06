namespace Digital.Test.Unit.Mediators.Pod.Podium.FaceVerification.Models
{
    public class ResultDataTest
    {
        public string ReferenceNumber { get; set; }

        public long? Count { get; set; }

        public string Ott { get; set; }

        public static ResultDataTest Create(ResponseTest response)
        {
            if (response == null)
                return null;

            return new ResultDataTest()
            {
                ReferenceNumber = response.ReferenceNumber,
                Count = response.Count,
                Ott = response.Ott
            };
        }
    }
}
