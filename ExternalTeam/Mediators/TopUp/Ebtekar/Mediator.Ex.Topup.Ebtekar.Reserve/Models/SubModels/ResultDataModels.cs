
namespace Mediator.Ex.Topup.Ebtekar.Reserve.Models.SubModels
{
    public class ResultData
    {
        public string SaleID { get; set; }

        public string Operator { get; set; }

        public static ResultData Set(Response response)
        { 
            if(response == null) return null;

            return new ResultData
            {
                SaleID = response.SaleID,
                Operator = response.Operator,
            };
        }
    }
}
