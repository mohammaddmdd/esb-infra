namespace Mediator.Ex.SaftehV3Hovita.Finalize.Order.Models
{
    public class OutputRequest
    {
        public string DataToBeSigned { get; set; }

        public string DataToBeDisplayed { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                DataToBeSigned = inputRequest.SignedPdf,
                DataToBeDisplayed = inputRequest.DataToBeDisplayed
            };
        }
    }
}
