namespace Mediator.In.Core.CanDepositFromDeposit.Models
{
    public class ResultDataModel
    {
        public bool CanDepositFromDeposit { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                CanDepositFromDeposit = response.CanDepositFromDeposit
            };
        }
    }

   
}
