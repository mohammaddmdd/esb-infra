
namespace Test.Unit.Mediators.TopUp.Ebtekar.InternetPackReserve.Models.SubModels
{
    public class ResultDataTest
    {
        public string SaleId { get; set; }
        public string Operator { get; set; }
        public static ResultDataTest Create(ResponseTest response)
        {
            if (response == null)
                return null;
            return new ResultDataTest
            {
                SaleId = response.SaleId,
                Operator = response.Operator,
            };
        }
    }
}
