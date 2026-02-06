using Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResponseModels;

namespace Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResultModels
{
    public class EndorsementResult
    {
        public string IssuerType { get; set; }

        public string IssuerNN { get; set; }

        public string IssuerSanaCode { get; set; }

        public long? IssuerCellphone { get; set; }

        public string IssuerFullName { get; set; }

        public string IssuerAccountNumber { get; set; }

        public string IssuerAddress { get; set; }

        public string RecipientType { get; set; }

        public string RecipientNN { get; set; }

        public string RecipientSanaCode { get; set; }

        public long? RecipientCellphone { get; set; }

        public string RecipientFullName { get; set; }

        public string RecipientAddress { get; set; }

        public string Description { get; set; }

        public string CreationDate { get; set; }

        public string CreationTime { get; set; }

        internal static EndorsementResult Set(EndorsementResponse endorsement)
        {
            if (endorsement == null)
                return null;

            return new EndorsementResult
            {
                IssuerType = endorsement.IssuerType,
                IssuerNN = endorsement.IssuerNN,
                IssuerSanaCode = endorsement.IssuerSanaCode,
                IssuerCellphone = endorsement.IssuerCellphone,
                IssuerAccountNumber = endorsement.IssuerAccountNumber,
                IssuerFullName = endorsement.IssuerFullName,
                IssuerAddress = endorsement.IssuerAddress,
                RecipientType = endorsement.RecipientType,
                RecipientNN = endorsement.RecipientNN,
                RecipientSanaCode = endorsement.RecipientSanaCode,
                RecipientCellphone = endorsement.RecipientCellphone,
                RecipientFullName = endorsement.RecipientFullName,
                RecipientAddress = endorsement.RecipientAddress,
                Description = endorsement.Description,
                CreationDate = endorsement.CreationDate,
                CreationTime = endorsement.CreationTime
            };
        }
    }
}
