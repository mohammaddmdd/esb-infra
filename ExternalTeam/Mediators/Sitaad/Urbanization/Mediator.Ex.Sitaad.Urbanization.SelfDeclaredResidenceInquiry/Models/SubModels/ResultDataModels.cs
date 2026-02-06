namespace Mediator.Ex.Sitaad.Urbanization.SelfDeclaredResidenceInquiry.Models.SubModels
{
    public class ResultData
    {
        public ResidentVerificationResult ResidentVerification { get; set; }
       
        public static ResultData Set(Data data)
        {
            if (data == null) return null;

            return new ResultData
            {
                ResidentVerification = ResidentVerificationResult.Set(data.IsVerified)
            };
        }
    }
}
