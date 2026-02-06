using Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResponseModels.BlockCredit;

namespace Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Result.Models.ResultModels.BlockCredit
{
    public class ResultBlockCreditUser
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public string ProfileImage { get; set; }

        public static ResultBlockCreditUser Create(ResponseBlockCreditUser response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultBlockCreditUser
            {
                Id = response.Id,
                Name = response.Name,
                ProfileImage = response.ProfileImage,
                SsoId = response.SsoId,
                SsoIssuerCode = response.SsoIssuerCode,
            };
        }
    }
}
