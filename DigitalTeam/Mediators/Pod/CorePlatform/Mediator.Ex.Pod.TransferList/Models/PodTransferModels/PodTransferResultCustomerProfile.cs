using Mediator.Ex.Pod.TransferList.Helpers;
using Mediator.Ex.Pod.TransferList.Models.ResponseModels;

namespace Mediator.Ex.Pod.TransferList.Models.PodTransferModels
{
    public class PodTransferResultCustomerProfile
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string NickName { get; set; }

        public string JoinDate { get; set; }

        public long? UserId { get; set; }

        public string UserName { get; set; }

        public string SsoId { get; set; }

        public bool? RegisteredInSayyah { get; set; }

        internal static PodTransferResultCustomerProfile Create(ResponseCustomerProfileSrv data)
        {
            if (data == null) return null;

            return new PodTransferResultCustomerProfile()
            {
                FirstName = data.FirstName,
                JoinDate = data.JoinDate.ToSafeStringDateTimeWithoutDefault(),
                LastName = data.LastName,
                NickName = data.NickName,
                RegisteredInSayyah = data.RegisteredInSayyah,
                SsoId = data.SsoId,
                UserId = data.UserId,
                UserName = data.UserName
            };
        }
    }
}
