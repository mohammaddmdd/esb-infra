namespace Mediator.Pol.CalculateFeeAmount.Models
{
    public class ResultData
    {
        public double? FeeAmount { get; set; }

        public static ResultData Set(Response response)
        {
            if (response?.FeeAmount == null)
                return null;

            return new ResultData
            {
                FeeAmount = response.FeeAmount
            };
        }
    }
}
