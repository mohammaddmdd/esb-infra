using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Simata.GuaranteeFinalizeInit.Models
{
    public class OutputRequestTest
    {
        public string DataToBeSigned { get; set; }

        public string DataToBeDisplayed { get; set; }

        public static OutputRequestTest Set(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest
            {
                DataToBeSigned = inputRequest.SignedPdf,
                DataToBeDisplayed = inputRequest.DataToBeDisplayed
            };
        }
    }
}
