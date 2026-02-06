namespace Mediator.Ex.Samat.RelationshipsV3.Models
{
    public class OutputRequest
    {
        public string SamatRequestNo { get; set; }

        public long CustomerType { get; set; }

        public string NationalIdOrLegalId { get; set; }

        public string BirthDateOrRegisterDate { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                SamatRequestNo = inputRequest.SamatRequestNo,
                CustomerType = inputRequest.CustomerType,
                NationalIdOrLegalId = inputRequest.NationalIdOrLegalId,
                BirthDateOrRegisterDate = inputRequest.BirthDateOrRegisterDate
            };
        }
    }
}
