
namespace Mediator.Ex.Safteh.SettlementRequest.Models.SubModels
{
    public class ResultData
    {
        public string RequestId { get; set; }
        public string UnSignedPdf { get; set; }
        public static ResultData Create(Response response)
        {
            return response?.Info != null
                ? new ResultData { RequestId = response.Info.RequestId, UnSignedPdf = response.Info.UnSignedPdf }
                : null;
        }
    }
}
