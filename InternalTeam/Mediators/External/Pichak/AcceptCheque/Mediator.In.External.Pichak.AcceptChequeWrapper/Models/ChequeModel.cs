namespace Mediator.In.External.Pichak.AcceptChequeWrapper.Models
{
    class ChequeModel
    {
        public string BankCode { get; set; }
        public string SayadId { get; set; }
        public short Accept { get; set; }
        public string AcceptDescription { get; set; }
        public string Acceptor { get; set; }
        public string AcceptorAgent { get; set; }
    }
}
