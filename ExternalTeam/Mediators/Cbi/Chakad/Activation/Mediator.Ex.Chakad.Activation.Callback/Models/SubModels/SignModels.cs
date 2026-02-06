
namespace Mediator.Ex.Chakad.Activation.Callback.Models.SubModels
{
    public class SignActivationInputRequest
    {
        public string Cms { get; set; }

        public int SigningStatus { get; set; }

        public string SignerShahabId { get; set; }

        public int TokenType { get; set; }

        public string SignerOrganizationShahabId { get; set; }

        public int LegalStamp { get; set; }

        public string SignDate { get; set; }
    }
}
