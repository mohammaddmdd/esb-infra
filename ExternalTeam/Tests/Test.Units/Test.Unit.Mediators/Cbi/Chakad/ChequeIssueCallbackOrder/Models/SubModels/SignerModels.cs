namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCallbackOrder.Models.SubModels
{
    public class InputSignerTest
    {
        public InputChequeSignerTest Signer { get; set; }

        public InputSignGrantorTest SignGrantor { get; set; }

        public int LegalStamp { get; set; }
    }

    public class InputChequeSignerTest
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }
    }

    public class InputSignGrantorTest
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }
    }
}
