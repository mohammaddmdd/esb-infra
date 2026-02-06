namespace Mediator.Ex.Topup.Ebtekar.InternetPackReserve.Models.SubModels
{
    public class ResultData
    {
        public string SaleId { get; set; }
        public string Operator { get; set; }
        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;
            return new ResultData
            {
                SaleId = response.SaleId,
                Operator = response.Operator,
            };
        }
    }
}
