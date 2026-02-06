namespace Mediator.Ex.Chakad.ChequeIssue.App.Callback.Models.SubModels
{
    public class InputSigner
    {
        public InputChequeSigner Signer { get; set; }

        public InputSignGrantor SignGrantor { get; set; }

        public int LegalStamp { get; set; }
    }

    public class InputChequeSigner
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }
    }

    public class InputSignGrantor
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public int IdType { get; set; }

        public string ShahabId { get; set; }
    }
}
