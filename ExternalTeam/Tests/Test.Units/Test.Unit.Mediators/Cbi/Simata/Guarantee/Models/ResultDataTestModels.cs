namespace Test.Unit.Mediators.Cbi.Simata.Guarantee.Models
{
    public class ResultDataTest
    {
        public string RequestId { get; set; }

        public string UnSignedPdf { get; set; }

        public static ResultDataTest Set(ResponseTest response)
        {
            if (response?.Info == null)
                return null;

            return new ResultDataTest()
            {
                RequestId = response.Info.RequestId,
                UnSignedPdf = response.Info.UnSignedPdf
            };
        }
    }
}
