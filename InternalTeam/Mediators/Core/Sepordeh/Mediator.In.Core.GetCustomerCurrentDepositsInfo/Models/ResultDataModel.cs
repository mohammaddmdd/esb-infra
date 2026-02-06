namespace Mediator.In.Core.GetCustomerCurrentDepositsInfo.Models
{
    public class ResultDataModel
    {
        public string CustomerNumber { get; set; }
        public List<CurrentDepositInfoVO> CurrentDepositInfo { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                CustomerNumber = responseModel.CustomerNumber,
                CurrentDepositInfo = responseModel.DepositInfoVOs?.CurrentDepositInfoVO
            };
        }
    }
}
