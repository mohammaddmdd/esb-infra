using Mediator.Ex.PodIpg.ApplyVoucher.Models.ResponseModels;
namespace Mediator.Ex.PodIpg.ApplyVoucher.Models.ResultModels
{
    public class ResultUser
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public string ProfileImage { get; set; }

        internal static ResultUser Create(ResponseUserSrv data)
        {
            if (data == null)
                return null;
            return new ResultUser()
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
