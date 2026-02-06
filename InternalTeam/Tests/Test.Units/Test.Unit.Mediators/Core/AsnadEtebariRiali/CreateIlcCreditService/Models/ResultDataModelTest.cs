namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.CreateIlcCreditService.Models
{
    public class ResultDataModelTest
    {
        public string CreditNumber { get; set; }

        public static ResultDataModelTest Create(ResponseModelTest response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModelTest
            {
                CreditNumber = response.CreateIlcCreditVO?.CreditNumber
            };
        }
    }
}
