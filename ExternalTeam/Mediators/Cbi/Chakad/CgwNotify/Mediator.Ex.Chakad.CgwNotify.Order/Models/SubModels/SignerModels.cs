namespace Mediator.Ex.Chakad.CgwNotify.Order.Models.SubModels
{   
    public class Signers
    {
        public string SignerName { get; set; }
        
        public string SignerIdCode { get; set; }

        public string SignerShahabId { get; set; }

        public int? LegalStamp { get; set; }

        public bool? Signer { get; set; }

        public string SignerIdentifierType { get; set; }              
    }
}
