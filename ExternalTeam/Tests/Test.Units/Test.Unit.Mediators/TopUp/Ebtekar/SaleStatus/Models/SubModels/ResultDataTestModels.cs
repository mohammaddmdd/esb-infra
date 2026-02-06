namespace Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Models.SubModels
{
    public class ResultDataTest
    {
        public string TransactionID { get; set; }

        public static ResultDataTest Set(ResponseTest response)
        {
            if (response == null) return null;

            return new ResultDataTest
            {
                TransactionID = response.TransactionID
            };
        }
    }
}
