namespace Mediator.Ex.SaftehV3Hovita.FinalizePromissoryWithPaymentV1.Order.Models
{
    public class OutputRequest
    {
        public string DataToBeSigned { get; set; }

        public string DataToBeDisplayed { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string dataToBeDisplayed)
        {
            if (inputRequest is null || dataToBeDisplayed is null) 
                return null;

            return new OutputRequest
            {
                DataToBeSigned = inputRequest.SignedPdf,
                DataToBeDisplayed = dataToBeDisplayed
            };
        }
    }
}
