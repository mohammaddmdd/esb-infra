namespace Mediator.In.Core.CalculateSatnaCommissionAndSendDateTime.Models
{
    public class ResultDataModel
    {
        public string SendDateToCentralBank { get; set; }
        public string SendTimeToCentralBank { get; set; }
        public string CommissionAmount { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                SendDateToCentralBank = responseModel.SendDateToCentralBank,
                SendTimeToCentralBank = responseModel.SendTimeToCentralBank,
                CommissionAmount = responseModel.CommissionAmount
            };
        }
    }
}
