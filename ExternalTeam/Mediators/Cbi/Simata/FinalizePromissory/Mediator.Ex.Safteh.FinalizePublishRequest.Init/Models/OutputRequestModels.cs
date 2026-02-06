namespace Mediator.Ex.Safteh.FinalizePublishRequest.Init.Models
{
    public class OutputRequest
    {
        public string DataToBeSigned { get; set; }
        public string DataToBeDisplayed { get; set; }
        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;
            return new OutputRequest
            {
                DataToBeSigned = inputRequest.SignedPdf,
                DataToBeDisplayed = inputRequest.DataToBeDisplayed
            };
        }
    }
}