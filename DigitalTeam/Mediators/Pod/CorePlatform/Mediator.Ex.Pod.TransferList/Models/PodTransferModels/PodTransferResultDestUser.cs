using Mediator.Ex.Pod.TransferList.Models.ResponseModels;

namespace Mediator.Ex.Pod.TransferList.Models.PodTransferModels
{
    public class PodTransferResultDestUser
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public string ProfileImage { get; set; }

        internal static PodTransferResultDestUser Create(ResponseDestUserSrv data)
        {
            if (data == null) return null;

            return new PodTransferResultDestUser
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
