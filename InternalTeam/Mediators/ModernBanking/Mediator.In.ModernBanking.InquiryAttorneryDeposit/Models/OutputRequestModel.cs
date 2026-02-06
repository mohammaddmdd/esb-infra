using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.ModernBanking.InquiryAttorneryDeposit.Models
{
    public class OutputRequestModel
    {
        public long planUniqueNumber { get; set; }
        public string depositNumber { get; set; }
        public string nationalCode { get; set; }
        public string iban { get; set; }

        public static byte[] Create(InputRequestModel inputRequest)
        {
            return new OutputRequestModel
            {
                depositNumber = inputRequest.DepositNumber,
                iban = inputRequest.Iban,
                nationalCode = inputRequest.NationalCode,
                planUniqueNumber = inputRequest.PlanUniqueNumber,

            }.ToJson().ConvertToBytes();
        }
    }
}
