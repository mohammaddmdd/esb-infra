using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models.ResponseModels;
namespace Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models.ResultModels
{
    public class ResultBlockedUser
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public string ProfileImage { get; set; }

        public static ResultBlockedUser Create(ResponseBlockedUser data)
        {
            if (data == null)
                return null;

            return new ResultBlockedUser()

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
