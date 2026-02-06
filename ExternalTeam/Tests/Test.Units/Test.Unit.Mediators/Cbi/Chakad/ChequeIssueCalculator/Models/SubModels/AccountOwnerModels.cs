using Mediator.Ex.Chakad.ChequeIssue.Calculator.Extensions;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models.SubModels
{
    public class OutputAccountOwnerTest
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }

        public static OutputAccountOwnerTest Set(SearchCustomerByNumberResultDataTest resultData)
        {
            if (resultData == null)
                return null;

            return new OutputAccountOwnerTest()
            {
                Name = resultData.FirstName + " " + resultData.LastName,
                IdCode = resultData.NationalCode,
                IdType = resultData.CustomerType.ToIdType(),
                ShahabId = resultData.Shahab
            };
        }
    }
}
