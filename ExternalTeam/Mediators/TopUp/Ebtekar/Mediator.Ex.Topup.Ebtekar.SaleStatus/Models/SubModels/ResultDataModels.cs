namespace Mediator.Ex.Topup.Ebtekar.SaleStatus.Models.SubModels
{
    public class ResultData
    {
        public string TransactionID { get; set; }

        public static ResultData Set(Response response)
        {
            if (response == null) return null;

            return new ResultData
            {
                TransactionID = response.TransactionID
            };
        }
    }
}