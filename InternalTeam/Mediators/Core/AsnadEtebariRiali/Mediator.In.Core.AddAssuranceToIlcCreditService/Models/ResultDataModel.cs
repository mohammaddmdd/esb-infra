namespace Mediator.In.Core.AddAssuranceToIlcCreditService.Models
{
    public class ResultDataModel
    {
        public string CreditNumber { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null || response.AddAssuranceVO == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                CreditNumber = response.AddAssuranceVO.CreditNumber
            };
        }
    }
}
