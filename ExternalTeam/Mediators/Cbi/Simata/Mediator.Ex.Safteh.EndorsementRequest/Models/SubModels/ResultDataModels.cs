
namespace Mediator.Ex.Safteh.EndorsementRequest.Models.SubModels
{
    public class ResultData
    {
        public string RequestId { get; set; }
        public string UnSignedPdf { get; set; }

        internal static ResultData Create(Response response)
        {
            if (response?.Info == null)
                return null;

            return new ResultData
            {
                RequestId = response.Info.RequestId,
                UnSignedPdf = response.Info.UnSignedPdf
            };
        }
    }
}
