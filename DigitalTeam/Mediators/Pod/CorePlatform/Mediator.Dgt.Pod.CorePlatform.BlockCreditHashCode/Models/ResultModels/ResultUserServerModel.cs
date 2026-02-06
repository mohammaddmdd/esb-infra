using Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResultModels
{
    public class ResultUserServer
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public string ProfileImage { get; set; }


        public static ResultUserServer Create(ResponseUserServer data)
        {
            if (data == null)
                return null;

            return new ResultUserServer()
            {
                Id = data.Id,
                Name = data.Name,
                ProfileImage = data.ProfileImage,
                SsoId = data.SsoId,
                SsoIssuerCode = data.SsoIssuerCode

            };
        }


    }
}
