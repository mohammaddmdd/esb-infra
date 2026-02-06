namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.AddAssuranceToIlcCreditService.Models
{
    public class ResultDataModelTest
    {
        public string CreditNumber { get; set; }

        public static ResultDataModelTest Create(ResponseModelTest response)
        {
            if (response == null || response.AddAssuranceVO == null)
            {
                return null;
            }

            return new ResultDataModelTest
            {
                CreditNumber = response.AddAssuranceVO.CreditNumber
            };
        }
    }
}
