using Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models.ResultModels
{
    public class ResultUserSrv : ResulteBaseUserInfo
    {
        public static ResultUserSrv Create(ResponseUserSrv data)
        {
            if (data == null)
                return null;

            return new ResultUserSrv()
            {
                Id = data.Id,
                Name = data.Name,
                SsoId = data.SsoId,
                SsoIssuerCode = data.SsoIssuerCode,
                ProfileImage = data.ProfileImage,
            };
        }
    }
}
