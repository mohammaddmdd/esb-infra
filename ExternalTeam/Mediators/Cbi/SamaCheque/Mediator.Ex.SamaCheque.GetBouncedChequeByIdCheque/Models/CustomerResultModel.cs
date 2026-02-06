using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.SamaCheque.GetBouncedChequeByIdCheque.Models
{
    public class CustomerResult
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalId { get; set; }
        public int? PersonType { get; set; }
        public int? CustomerType { get; set; }

        internal static CustomerResult Set(CustomerModel response)
        {
            if (response == null)
                return null;

            return new CustomerResult
            {
                FirstName = response.FirstName,
                LastName = response.LastName,
                NationalId = response.NationalId,
                PersonType = response.PersonType?.ToSafeInt() ?? null,
                CustomerType = response.CustomerType?.ToSafeInt() ?? null
            };
        }
    }
}
