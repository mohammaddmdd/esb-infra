namespace Mediator.Ex.Cbi.AcquirerInquiryIban.Models
{
    public class AccountOwner
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }
    }

    public class AccountOwnerResult: AccountOwner
    {       
        internal static AccountOwnerResult Set(AccountOwner accountOwner)
        {
            if (accountOwner == null)
                return null;

            return new AccountOwnerResult()
            {
                FirstName = accountOwner.FirstName,
                LastName = accountOwner.LastName
            };
        }
    }
}
