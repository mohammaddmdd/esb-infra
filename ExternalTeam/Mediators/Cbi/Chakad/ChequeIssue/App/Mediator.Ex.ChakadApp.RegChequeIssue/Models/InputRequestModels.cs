using Mediator.Ex.ChakadApp.RegChequeIssue.Models.SubModels;
namespace Mediator.Ex.ChakadApp.RegChequeIssue.Models
{
    public class InputRequest
    {
        public Cheque Cheque { get; set; }

        public Sign Sign { get; set; }
    }

    public class InputRequestModern
    {
        public string RequestId { get; set; }

        public string BranchCode { get; set; }

        public List<Signers> Signers { get; set; }

        public int? MinimumRequiredSigner { get; set; }

        public bool? Notify { get; set; }

        public string PaymentId { get; set; }
    }
}
