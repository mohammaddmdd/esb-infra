
namespace Test.Unit.Mediators.Cbi.Simata.EndorsementRequest.Models.SubTestModels
{
    public class ResultDataTest
    {
        public string RequestId { get; set; }
        public string UnSignedPdf { get; set; }

        internal static ResultDataTest Create(ResponseTest response)
        {
            if (response?.Info == null)
                return null;

            return new ResultDataTest
            {
                RequestId = response.Info.RequestId,
                UnSignedPdf = response.Info.UnSignedPdf
            };
        }
    }
}
