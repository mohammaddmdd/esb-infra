using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models
{
    public class ResultData
    {
        public string Ott { get; set; }
        public int Count { get; set; }
        public string ReferenceNumber { get; set; }
        public ResultRoot Loan { get; set; }
        public static ResultData Set(Response response)
        {
            if (response == null) return null;

            return new ResultData()
            {
                Count = response.Count,
                Ott = response.Ott,
                ReferenceNumber = response.ReferenceNumber,
                Loan = response.Result
            };
        }
    }
}
