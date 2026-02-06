namespace Mediator.In.Core.CreateIlcCreditService.Models
{
    public class ResultDataModel
    {
        public string CreditNumber { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                CreditNumber = response.CreateIlcCreditVO?.CreditNumber
            };
        }
    }
}
