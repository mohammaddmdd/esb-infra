using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Pol.GetPolPayCustomerAccount.Models.SubModels
{
    public class ResultData
    {
        public List<CustomerAccountResult> CustomerAccountList { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;

            return new ResultData
            {
                CustomerAccountList = response.CustomerAccountResponseList.AnyNotNull()
                   ? response.CustomerAccountResponseList.Select(CustomerAccountResult.Create).ToList()
                   : new List<CustomerAccountResult>()
            };
        }
    }
    public class CustomerAccountResult
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string NationalCode { get; set; }

        public string CellPhoneNumber { get; set; }

        public string MessageIdentifier { get; set; }

        public string CustomerNumber { get; set; }

        public string IbanNumber { get; set; }

        public string State { get; set; }

        public string BranchCode { get; set; }

        public string BranchName { get; set; }

        public string Terminal { get; set; }

        public string ProviderType { get; set; }

        public string RegistrationDate { get; set; }

        public string TerminalTypeTitle { get; set; }

        public string UpdateDate { get; set; }

        public string IbanState { get; set; }

        public static CustomerAccountResult Create(CustomerDTO customer)
        {
            if (customer is null)
                return null;
            return new CustomerAccountResult
            {
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                NationalCode = customer.NationalCode,
                CellPhoneNumber = customer.CellPhoneNumber,
                MessageIdentifier = customer.MessageIdentifier,
                CustomerNumber = customer.CustomerNumber,
                IbanNumber = customer.IbanNumber,
                State = customer.State,
                BranchCode = customer.BranchCode,
                BranchName = customer.BranchName,
                Terminal = customer.Terminal,
                ProviderType = customer.ProviderType,
                RegistrationDate = customer.RegistrationDate,
                TerminalTypeTitle = customer.TerminalTypeTitle,
                UpdateDate = customer.UpdateDate,
                IbanState = customer.IbanState,
            };
        }
    }
}
