using Mediator.Ex.Safteh.SettlementFinalize.Calculator.Models.SubModels;

namespace Mediator.Ex.Safteh.SettlementFinalize.Calculator.Models
{
    public class OutputRequest
    {
        public string RequestId { get; set; }
        public string SignedPdf { get; set; }
        public string ClientInfo { get; set; }
        public static OutputRequest Create(InputRequest inputRequest, BankSignResultData bankSignResult)
        {
            if (inputRequest == null || bankSignResult == null)
                return null;
            return new OutputRequest()
            {
                RequestId = inputRequest.RequestId,
                SignedPdf = bankSignResult.SignedData,
                ClientInfo = inputRequest.ClientInfo,
            };
        }
    }
}
