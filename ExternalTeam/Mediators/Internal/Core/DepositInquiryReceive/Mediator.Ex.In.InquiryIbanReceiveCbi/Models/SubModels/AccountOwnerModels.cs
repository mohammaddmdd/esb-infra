namespace Mediator.Ex.In.InquiryIbanReceiveCbi.Models.SubModels
{
    public class AccountOwnerResult
    {
        public AccountOwnerResult()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
        }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public static AccountOwnerResult Create(SharedCustomerResponse sharedCustomer)
        {
            if (sharedCustomer is null)
                return null;

            return new AccountOwnerResult
            {
                FirstName = sharedCustomer.FirstName,
                LastName = string.IsNullOrWhiteSpace(sharedCustomer.FirstName) && string.IsNullOrWhiteSpace(sharedCustomer.LastName) ? sharedCustomer.Title : sharedCustomer.LastName,
            };
        }

    }

}
