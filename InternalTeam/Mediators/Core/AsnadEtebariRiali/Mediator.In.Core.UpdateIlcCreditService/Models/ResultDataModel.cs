namespace Mediator.In.Core.UpdateIlcCreditService.Models
{
    public class ResultDataModel
    {
        public string CreditNumber { get; set; }

        public static ResultDataModel Create(string creditNumber)
        {

            return string.IsNullOrEmpty(creditNumber) ? null : new ResultDataModel()
            {
                CreditNumber = creditNumber
            };
        }
    }
}
