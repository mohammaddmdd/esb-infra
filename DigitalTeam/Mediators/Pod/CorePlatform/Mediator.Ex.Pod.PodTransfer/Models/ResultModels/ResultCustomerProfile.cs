using Mediator.Ex.Pod.PodTransfer.Helper;
using Mediator.Ex.Pod.PodTransfer.Models.ResponseModels;

namespace Mediator.Ex.Pod.PodTransfer.Models.ResultModels
{
    public class ResultCustomerProfile
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string NickName { get; set; }

        public string JoinDate { get; set; }

        public long? UserId { get; set; }

        public string UserName { get; set; }

        public string SsoId { get; set; }

        public bool? RegisteredInSayyah { get; set; }

        internal static ResultCustomerProfile Create(ResponseCustomerProfileSrv data)
        {
            if (data == null) return null;

            return new ResultCustomerProfile()
            {
                FirstName = data.FirstName,
                LastName = data.LastName,
                NickName = data.NickName,
                JoinDate = data.JoinDate.ToSafeStringDateTimeWithoutDefault(),
                UserId = data.UserId,
                UserName = data.UserName,
                SsoId = data.SsoId,
                RegisteredInSayyah = data.RegisteredInSayyah
            };
        }
    }
}
