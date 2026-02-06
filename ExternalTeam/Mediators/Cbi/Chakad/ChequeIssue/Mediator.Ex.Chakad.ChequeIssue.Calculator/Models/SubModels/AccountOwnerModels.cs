using Mediator.Ex.Chakad.ChequeIssue.Calculator.Extensions;

namespace Mediator.Ex.Chakad.ChequeIssue.Calculator.Models.SubModels
{
    public class OutputAccountOwner
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }

        public static OutputAccountOwner SetRealPerson(SearchCustomerByNumberResultData resultData)
        {
            if (resultData == null)
                return null;

            return new OutputAccountOwner()
            {
                Name = resultData.FirstName + " " + resultData.LastName,
                IdCode = resultData.NationalCode,
                IdType = resultData.CustomerType.ToIdType(),
                ShahabId = resultData.Shahab
            };
        }

        public static OutputAccountOwner SetLegalPerson(SearchCustomerByNumberResultData resultData)
        {
            if (resultData == null)
                return null;

            return new OutputAccountOwner()
            {
                Name = resultData.Name,
                IdCode = resultData.NationalCode,
                IdType = resultData.CustomerType.ToIdType(),
                ShahabId = resultData.Shahab
            };
        }
    }
}
