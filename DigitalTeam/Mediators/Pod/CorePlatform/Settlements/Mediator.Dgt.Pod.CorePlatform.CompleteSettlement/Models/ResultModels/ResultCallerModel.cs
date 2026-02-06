using Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResultModels
{
    public class ResultCaller : ResultBaseUser
    {
        public static ResultCaller Create(ResponseCaller data)
        {
            if (data == null)
                return null;

            return new ResultCaller()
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