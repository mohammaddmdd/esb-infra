using Mediator.Ex.Pod.PodTransfer.Models.ResponseModels;

namespace Mediator.Ex.Pod.PodTransfer.Models.ResultModels
{
    public class ResultDestUser
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public string ProfileImage { get; set; }

        internal static ResultDestUser Create(ResponseDestUserSrv data)
        {
            if (data == null) return null;

            return new ResultDestUser()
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
