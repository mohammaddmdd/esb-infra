using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResultModels
{
    public class UserSrvResult
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public string ProfileImage { get; set; }

        public static UserSrvResult Set(UserSrv response)
        {
            if (response == null)
                return null;

            return new UserSrvResult
            {
                Id = response.Id,
                Name = response.Name,
                SsoId = response.SsoId,
                SsoIssuerCode = response.SsoIssuerCode,
                ProfileImage = response.ProfileImage
            };
        }
    }
}
