namespace Mediator.Ex.CbiLoan.CustomerReception.Models.SubModels
{
    public class ResultData
    {
        public string CustomerReceptionResult { get; set; }

        public static ResultData Set(string customerReception)
        {
            if (string.IsNullOrEmpty(customerReception)) return null;

            return new ResultData {
                CustomerReceptionResult= customerReception
            };
        }
    }
}
