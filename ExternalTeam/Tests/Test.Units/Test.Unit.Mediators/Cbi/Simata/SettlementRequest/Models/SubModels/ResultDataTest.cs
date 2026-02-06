namespace Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Models.SubModels
{
    public class ResultDataTest
    {
        public string RequestId { get; set; }
        public string UnSignedPdf { get; set; }
        public static ResultDataTest Create(ResponseTest response)
        {
            return response?.Info != null
                ? new ResultDataTest { RequestId = response.Info.RequestId, UnSignedPdf = response.Info.UnSignedPdf }
                : null;
        }
    }
}
