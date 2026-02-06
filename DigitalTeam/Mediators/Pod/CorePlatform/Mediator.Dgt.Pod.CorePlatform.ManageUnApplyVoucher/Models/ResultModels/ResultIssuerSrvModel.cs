using Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models.ResultModels
{
    public class ResultIssuerSrv : ResulteBaseUserInfo
    {
        public static ResultIssuerSrv Create(ResponseIssuerSrv data)
        {
            if (data == null)
                return null;

            return new ResultIssuerSrv()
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
