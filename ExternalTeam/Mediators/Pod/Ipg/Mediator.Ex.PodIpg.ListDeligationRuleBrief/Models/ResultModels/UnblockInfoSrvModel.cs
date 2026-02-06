using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Extentions;
using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResultModels
{
    public class UnblockInfoSrvResult
    {
        public long? Id { get; set; }

        public string CreationDate { get; set; }

        public UserSrvResult Issuer { get; set; }

        public string Description { get; set; }

        public LetterSrvResult UnblockInfoLetterSrv { get; set; }

        public static UnblockInfoSrvResult Set(UnblockInfoSrv response)
        {
            if (response == null)
                return null;

            return new UnblockInfoSrvResult
            {
                Id = response.Id,
                CreationDate = response.CreationDate.ToSafeStringDateTimeWithoutDefault(),
                Issuer = UserSrvResult.Set(response.Issuer),
                Description = response.Description,
                UnblockInfoLetterSrv = LetterSrvResult.Set(response.UnblockInfoLetterSrv)
            };
        }
    }
}
