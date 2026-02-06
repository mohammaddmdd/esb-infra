using Mediator.Dgt.In.DepositInfoByCardNumber.AccountInfoLight.Models.ResponseModels;

namespace Mediator.Dgt.In.DepositInfoByCardNumber.AccountInfoLight.Models.ResultModels
{
    public class ResultCustomerPortion
    {
        public string CustomerNumber { get; set; }
        public int Portion { get; set; }

        public static ResultCustomerPortion Create(ResponseCustomerPortion response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultCustomerPortion()
            {
                CustomerNumber = response.CustomerNumber,
                Portion = response.Portion
            };
        }
    }
}
