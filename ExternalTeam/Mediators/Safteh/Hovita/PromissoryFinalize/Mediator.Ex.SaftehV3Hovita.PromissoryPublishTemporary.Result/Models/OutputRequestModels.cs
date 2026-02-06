namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishTemporary.Result.Models
{
    public class SsoOutputRequest
    {
        public string DataToBeSigned { get; set; }

        public string DataToBeDisplayed { get; set; }

        public static SsoOutputRequest Create(InputRequest inputRequest,string dataToBeDisplayed)
        {
            if (inputRequest is null) return null;
            return new SsoOutputRequest
            {
                DataToBeSigned = inputRequest.ResultData.UnSignedPdf,
                DataToBeDisplayed = dataToBeDisplayed
            };
        }
    }
}
