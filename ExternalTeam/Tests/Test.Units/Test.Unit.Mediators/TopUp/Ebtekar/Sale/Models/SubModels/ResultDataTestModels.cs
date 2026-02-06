
namespace Test.Unit.Mediators.TopUp.Ebtekar.Sale.Models.SubModels
{
    public class ResultDataTest
    {
        public string TransactionID { get; set; }
        public string OrigResponseMessage { get; set; }
        public string CommandStatus { get; set; }
        public string SaleID { get; set; }

        public static ResultDataTest Create(ResponseTest response)
        {
            if (response == null)
                return null;
            return new ResultDataTest
            {
                CommandStatus = response.CommandStatus,
                OrigResponseMessage = response.OrigResponseMessage,
                SaleID = response.SaleID,
                TransactionID = response.TransactionID,
            };
        }
    }
}
