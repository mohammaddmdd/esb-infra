namespace Mediator.Ex.Safteh.PublishRequestPromissory.Models
{
    public class ResultData
    {
        public string RequestId { get; set; }

        public string UnSignedPdf { get; set; }

        internal static ResultData Set(Response response)
        {
            if (response == null || response.Info == null)
                return null;

            return new ResultData()
            {
                RequestId = response.Info?.RequestId,
                UnSignedPdf = response.Info?.UnSignedPdf
            };
        }
    }
}
