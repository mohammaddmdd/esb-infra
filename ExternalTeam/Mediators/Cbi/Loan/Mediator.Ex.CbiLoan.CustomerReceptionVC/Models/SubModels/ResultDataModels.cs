
namespace Mediator.Ex.CbiLoan.CustomerReceptionVC.Models.SubModels
{
    public class ResultData
    {
        public string CustomerReceptionVCResult { get; set; }

        public static ResultData Set(string customerReceptionVc)
        {
            if (string.IsNullOrEmpty(customerReceptionVc)) return null;

            return new ResultData
            {
                CustomerReceptionVCResult = customerReceptionVc
            };
        }
    }
}
