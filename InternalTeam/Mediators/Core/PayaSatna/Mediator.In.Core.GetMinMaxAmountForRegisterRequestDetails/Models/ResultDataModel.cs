namespace Mediator.In.Core.GetMinMaxAmountForRegisterRequestDetails.Models
{
    public class ResultDataModel
    {
        public string PayaMinPayOrderAmount { get; set; }
        public string PayaMaxPayOrderAmount { get; set; }
        public string SatnaMinPayOrderAmount { get; set; }
        public string SatnaMaxPayOrderAmount { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                PayaMaxPayOrderAmount = response.AchMaxPayOrderAmount,
                PayaMinPayOrderAmount = response.AchMinPayOrderAmount,
                SatnaMaxPayOrderAmount = response.SatnaMaxPayOrderAmount,
                SatnaMinPayOrderAmount = response.SatnaMinPayOrderAmount,
            };
        }
    }

   
}
