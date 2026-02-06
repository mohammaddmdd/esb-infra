namespace Test.Unit.Mediators.TopUp.Ebtekar.Reserve.Models.SubModels
{
    public class ResultDataTest
    {
        public string SaleID { get; set; }

        public string Operator { get; set; }

        public static ResultDataTest Set(ResponseTest response)
        {
            if (response == null) return null;

            return new ResultDataTest
            {
                SaleID = response.SaleID,
                Operator = response.Operator,
            };
        }
    }
}
