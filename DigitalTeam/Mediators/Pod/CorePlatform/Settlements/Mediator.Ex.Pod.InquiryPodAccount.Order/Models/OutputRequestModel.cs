using Microsoft.Extensions.Logging;

namespace Mediator.Ex.Pod.InquiryPodAccount.Order.Models
{
    public class OutputRequest
    {
        public string Sheba { get; set; }

        public string DepositNumber { get; set; }

        public string CardNumber { get; set; }

        public string UserId { get; set; }

        public string CellphoneNumber { get; set; }

        public string NationalCode { get; set; }

        public string Amount { get; set; }

        public string RequestUUId { get; set; }

        public string BranchCode { get; set; }

        public string Token { get; set; }


        public static OutputRequest Create(InputRequest inputRequest, ILogger logger)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest()
            {
                CardNumber = inputRequest.SourceCardNumber,
                DepositNumber = inputRequest.SourceDepositNumber,
                Sheba = inputRequest.SourceIban,
                //Token=inputRequest.Token,
                //BranchCode = inputRequest.BranchCode,

            };
        }
    }
}