using Mediator.Pol.GetPolPayCustomerAccount.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Pol.GetPolPayCustomerAccount.Models
{
    public interface IRequestBody { }
    public class InputRequest :IRequestBody
    {
        public string CustomerNumber { get; set; }

        public string NationalCode { get; set; }

        public int? ProviderType { get; set; }

        public string IbanNumber { get; set; }

        internal void Validate()
        {
            var errorItems = new List<ErrorItem>();
            if (string.IsNullOrWhiteSpace(CustomerNumber) && string.IsNullOrWhiteSpace(NationalCode))
            {
                errorItems.Add(new ErrorItem { Code = (int)RsCodeType.EnterAtLeastOneOfTheParameters, ParamName = nameof(NationalCode), ParamPath = nameof(NationalCode) });
                errorItems.Add(new ErrorItem { Code = (int)RsCodeType.EnterAtLeastOneOfTheParameters, ParamName = nameof(CustomerNumber), ParamPath = nameof(CustomerNumber) });
            }
            if (errorItems.Any())
                throw new MediatorException("InvalidInput", (int)RsCodeType.WrongInputParameters, errorItems);
        }
    }
}
