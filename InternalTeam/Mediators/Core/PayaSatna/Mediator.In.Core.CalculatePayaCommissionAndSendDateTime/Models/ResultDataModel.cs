namespace Mediator.In.Core.CalculatePayaCommissionAndSendDateTime.Models
{
    public class ResultDataModel
    {
        public string SendDateToCentralBank { get; set; }
        public string SendTimeToCentralBank { get; set; }
        public string CommissionAmount { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                SendDateToCentralBank = response.SendDateToCentralBank,
                SendTimeToCentralBank = response.SendTimeToCentralBank,
                CommissionAmount = response.CommissionAmount
            };
        }
    }

}
