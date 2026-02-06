using Mediator.Ex.Sso.Sign.Order.Extensions;

namespace Mediator.Ex.Sso.Sign.Order.Models.SubModels
{
    public class OutputAccountOwner
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }

        public static OutputAccountOwner Set(SearchCustomerByNumberResultData resultData)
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
    }
}
