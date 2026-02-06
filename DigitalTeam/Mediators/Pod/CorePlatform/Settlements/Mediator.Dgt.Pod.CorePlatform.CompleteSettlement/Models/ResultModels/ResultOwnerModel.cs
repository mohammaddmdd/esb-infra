using Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResultModels
{
    public class ResultOwner : ResultBaseUser
    {
        public static ResultOwner Create(ResponseOwner data)
        {
            if (data == null)
                return null;

            return new ResultOwner()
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