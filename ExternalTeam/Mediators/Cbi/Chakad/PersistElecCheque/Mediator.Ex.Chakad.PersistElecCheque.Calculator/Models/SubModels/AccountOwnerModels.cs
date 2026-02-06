namespace Mediator.Ex.Chakad.PersistElecCheque.Calculator.Models.SubModels
{
    public class AccountOwnerInput
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public string IdType { get; set; }

        public string ShahabId { get; set; }
    }

    public class AccountOwnerOutput
    {
        public string AccountOwnerName { get; set; }

        public string AccountOwnerIdCode { get; set; }

        public string AccountOwnerShahabId { get; set; }

        public string AccountOwnerIdentifierType { get; set; }

        public static AccountOwnerOutput Set(AccountOwnerInput input)
        {
            if(input is null)
                return null;

            return new AccountOwnerOutput
            {
                AccountOwnerIdCode = input.IdCode,
                AccountOwnerIdentifierType = input.IdType,
                AccountOwnerName = input.Name,
                AccountOwnerShahabId = input.ShahabId
            };
        }
    }
}
