using Test.Unit.Mediators.Cbi.Simata.FinalizePublishRequestPromissoryCalculator.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Simata.FinalizePublishRequestPromissoryCalculator.Models
{
    public class OutputRequestTest
    {
        public string RequestId { get; set; }
        public string SignedPdf { get; set; }
        public long PaymentId { get; set; }
        public string ClientInfo { get; set; }

        public static OutputRequestTest Create(InputRequestTest inputRequest, BankSignResultDataTest bankSignResult)
        {
            if (inputRequest == null || bankSignResult == null)
                return null;
            return new OutputRequestTest()
            {
                RequestId = inputRequest.RequestId,
                SignedPdf = bankSignResult.SignedData,
                ClientInfo = inputRequest.ClientInfo,
                PaymentId = inputRequest.PaymentId,
            };
        }
    }
}
