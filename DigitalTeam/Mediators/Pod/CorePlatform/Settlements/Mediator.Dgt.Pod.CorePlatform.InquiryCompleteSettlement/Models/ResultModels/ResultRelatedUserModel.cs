using Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResultModels
{
    public class ResultRelatedUser : ResultBaseUser
    {
        public static ResultRelatedUser Create(ResponseRelatedUser data)
        {
            if (data == null)
                return null;

            return new ResultRelatedUser()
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