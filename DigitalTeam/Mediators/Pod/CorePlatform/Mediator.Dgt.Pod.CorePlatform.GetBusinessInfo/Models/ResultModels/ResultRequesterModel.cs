using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResultModels
{
    public class ResultRequester : ResultOwner
    {
        public string ProfileImage { get; set; }

        public static ResultRequester Create(ResponseRequester data)
        {
            if (data == null)
                return null;

            return new ResultRequester()
            {
                Id = data.Id,
                Name = data.Name,
                SsoId = data.SsoId,
                SsoIssuerCode = data.SsoIssuerCode,
                ProfileImage = data.ProfileImage
            };
        }

    }
}
