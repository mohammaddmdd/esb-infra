namespace Mediator.Ex.Safteh.Guarantee.Models
{
    public class ResultData
    {
        public string RequestId { get; set; }

        public string UnSignedPdf { get; set; }

        public static ResultData Set(Response response)
        {
            if (response?.Info == null)
                return null;

            return new ResultData()
            {
                RequestId = response.Info.RequestId,
                UnSignedPdf = response.Info.UnSignedPdf
            };
        }
    }
}
