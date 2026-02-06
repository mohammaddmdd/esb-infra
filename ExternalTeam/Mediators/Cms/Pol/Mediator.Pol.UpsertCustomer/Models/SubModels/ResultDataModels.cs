using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Pol.UpsertCustomer.Models.SubModels
{
    public class ResultData
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string NationalCode { get; set; }

        public string IbanNumber { get; set; }

        public int? State { get; set; }

        public bool? IbanState { get; set; }

        public static ResultData Create(CustomerDTO customer)
        {
            if (customer is null)
                return null;
            return new ResultData
            {
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                NationalCode = customer.NationalCode,
                IbanNumber = customer.IbanNumber,
                State = !string.IsNullOrWhiteSpace(customer.State) ? customer.State.ToSafeInt() : null ,
                IbanState = customer.IbanState != null ? customer.IbanState.ToSafeBool() : null,
            };
        }
    }
}
