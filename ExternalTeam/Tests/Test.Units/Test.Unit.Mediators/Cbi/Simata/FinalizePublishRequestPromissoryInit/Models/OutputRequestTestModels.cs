
namespace Test.Unit.Mediators.Cbi.Simata.FinalizePublishRequestPromissoryInit.Models
{
    internal class OutputRequestTest
    {
        public string DataToBeSigned { get; set; }
        public string DataToBeDisplayed { get; set; }
        public static OutputRequestTest Create(InputRequestTest inputRequest, string displayData)
        {
            if (inputRequest is null) return null;
            return new OutputRequestTest
            {
                DataToBeSigned = inputRequest.SignedPdf,
                DataToBeDisplayed = !string.IsNullOrWhiteSpace(inputRequest.DataToBeDisplayed) ? inputRequest.DataToBeDisplayed : displayData,
            };
        }
    }
}
