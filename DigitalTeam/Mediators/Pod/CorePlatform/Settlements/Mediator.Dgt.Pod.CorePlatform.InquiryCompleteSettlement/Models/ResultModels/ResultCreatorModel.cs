using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResultModels
{
    public class ResultCreator : ResultBaseUser
    {
        public static ResultCreator Create(ResponseCreator data)
        {
            if (data == null)
                return null;

            return new ResultCreator()
            {
                Name = data.Name,
                Id = data.Id,
                ProfileImage = data.ProfileImage,
                SsoId = data.SsoId,
                SsoIssuerCode = data.SsoIssuerCode
            };
        }
    }
}