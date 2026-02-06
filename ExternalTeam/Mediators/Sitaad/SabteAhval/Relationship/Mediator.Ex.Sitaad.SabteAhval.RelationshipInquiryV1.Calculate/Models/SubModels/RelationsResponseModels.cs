namespace Mediator.Ex.Sitaad.SabteAhval.RelationshipInquiryV1.Calculate.Models.SubModels
{
    public class EsbRelationsResponse
    {
        public string NationalCode { get; set; }

        public bool Status { get; set; }

        public static EsbRelationsResponse Create(EsbRelationsResponse relationsResponse)
        {
            if (relationsResponse is null)
                return null;

            return new EsbRelationsResponse
            {
                NationalCode = relationsResponse.NationalCode,
                Status = relationsResponse.Status,
            };
        }
    }
}
