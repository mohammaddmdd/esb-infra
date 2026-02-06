namespace Mediator.Ex.Chakad.PersistElecCheque.Calculator.Models.SubModels
{
    public class SignerInput
    {
        public Signer Signer { get; set; }
        
        public int? LegalStamp { get; set; }
    }

    public class Signer
    {
        public string Name { get; set; }

        public string IdCode { get; set; }

        public string IdType { get; set; }

        public string ShahabId { get; set; }
    }    

    public class SignerOutput
    {
        public string SignerName { get; set; }
        
        public string SignerIdCode { get; set; }

        public string SignerShahabId { get; set; }

        public int? LegalStamp { get; set; }

        public bool? Signer { get; set; }

        public string SignerIdentifierType { get; set; }       

        public static SignerOutput Set(SignerInput input)
        {
            if(input is null)
                return null;

            return new SignerOutput
            {
                LegalStamp = input.LegalStamp,
                SignerName = input.Signer.Name,
                SignerIdCode = input.Signer.IdCode,                
                SignerIdentifierType = input.Signer.IdType,
                SignerShahabId = input.Signer.ShahabId                
            };
        }
    }
}
