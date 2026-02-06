
namespace Test.Unit.Mediators.Cbi.Simata.SettlementFinalizeInit.Models
{
    public class OutputRequestTest
    {
        public string DataToBeSigned { get; set; }
        public string DataToBeDisplayed { get; set; }

        public static OutputRequestTest Create(InputRequestTest inputRequest, string displayData)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest
            {
                DataToBeDisplayed = !string.IsNullOrWhiteSpace(inputRequest.DataToBeDisplayed) ? inputRequest.DataToBeDisplayed : displayData,
                DataToBeSigned = inputRequest.SignedPdf
            };
        }
    }
}
