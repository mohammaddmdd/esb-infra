namespace Mediator.In.Core.CalculatePayaCommission.Models
{
    public class ResultDataModel
    {
        public string CommissionAmount { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                CommissionAmount = response.CommissionAmount
            };
        }
    }
   
}
