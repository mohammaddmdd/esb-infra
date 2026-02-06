namespace Test.Unit.Mediators.Cbi.Sayah.TransferAccountOwner.Models
{
    public class InputRequestTest
    {
        public string BankCode { get; set; }

        public string FollowCode { get; set; }

        public string OldNationalId { get; set; }

        public string OldLegalId { get; set; }

        public string OldAccountOwnerType { get; set; }

        public NewOwnerTest NewOwner { get; set; }
    }
}
