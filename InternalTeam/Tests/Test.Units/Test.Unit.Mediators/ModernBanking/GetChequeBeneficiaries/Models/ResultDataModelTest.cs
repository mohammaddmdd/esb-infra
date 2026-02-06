using System.Collections.Generic;

namespace Test.Unit.Mediators.ModernBanking.GetChequeBeneficiaries.Models
{
    public class ResultDataModelTest
    {
        public List<ChequeBeneficiary> ChequeBeneficiaries { get; set; }
         
    }

    public class ChequeBeneficiary
    {
        public string NationalCode { get; set; }
        public string CustomerType { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}


