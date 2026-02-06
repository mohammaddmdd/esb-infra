using Test.Unit.Mediators.Cbi.Simata.DeleteRequestCalculator.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Simata.DeleteRequestCalculator.Models
{
    public class OutputRequestTest
    {
        public string OperationType { get; set; }
        public string RequestId { get; set; }
        public string SignedPdf { get; set; }

        public static OutputRequestTest Create(InputRequestTest inputRequest, BankSignResultDataTest bankSignResult)
        {
            if (inputRequest == null || bankSignResult == null)
                return null;
            return new OutputRequestTest()
            {
                RequestId = inputRequest.RequestId,
                SignedPdf = bankSignResult.SignedData,
                OperationType = inputRequest.OperationType,
            };
        }
    }
}
