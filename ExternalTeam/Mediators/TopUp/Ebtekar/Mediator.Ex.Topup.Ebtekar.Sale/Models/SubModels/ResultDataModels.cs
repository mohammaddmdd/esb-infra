namespace Mediator.Ex.Topup.Ebtekar.Sale.Models.SubModels
{
    public class ResultData
    {
        public string TransactionID { get; set; }
        public string OrigResponseMessage { get; set; }
        public string CommandStatus { get; set; }
        public string SaleID { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;
            return new ResultData
            {
                CommandStatus = response.CommandStatus,
                OrigResponseMessage = response.OrigResponseMessage,
                SaleID = response.SaleID,
                TransactionID = response.TransactionID,
            };
        }
    }
}
