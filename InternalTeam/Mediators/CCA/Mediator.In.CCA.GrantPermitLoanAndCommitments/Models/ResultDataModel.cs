using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.CCA.GrantPermitLoanAndCommitments.Models
{
    public class ResultDataModel
    {
        public string Amount { get; set; }
        public bool IsGrantPermit { get; set; }
        public string PersianCalculationDate { get; set; }
        public List<string> RejectMessages { get; set; }


        public static ResultDataModel Create(ResponseModel response)
        {
            if (response != null && response.Data != null)
            {
                return new ResultDataModel
                {
                    Amount = response.Data.Amount,
                    IsGrantPermit = response.Data.IsGrantPermit.ToSafeBool(),
                    PersianCalculationDate = response.Data.PersianCalculationDate,
                    RejectMessages = response.Data.RejectMessages,
                };
            }
            return null;
        }
    }
}
