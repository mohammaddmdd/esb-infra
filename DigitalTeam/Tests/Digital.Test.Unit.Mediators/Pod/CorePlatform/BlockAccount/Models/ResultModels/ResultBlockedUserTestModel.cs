using Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models.ResultModels
{
    public class ResultBlockedUserTest
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public string ProfileImage { get; set; }

        public static ResultBlockedUserTest Create(ResponseBlockedUserTest data)
        {
            if (data == null)
                return null;

            return new ResultBlockedUserTest()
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