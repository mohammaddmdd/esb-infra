namespace Mediator.In.Core.RemainingPenaltyRemissionAmount.Models
{
    public class ResultDataModel
    {
        public string RemainPenaltyRemissionAmount { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                RemainPenaltyRemissionAmount = responseModel.RemainPenaltyRemissionAmount
            };
        }
    }
}
