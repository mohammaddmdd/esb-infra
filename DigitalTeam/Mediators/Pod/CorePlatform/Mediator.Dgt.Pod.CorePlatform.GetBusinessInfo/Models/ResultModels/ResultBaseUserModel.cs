using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResultModels
{
    public class ResultBaseUser
    {
        public long? Id { get; set; }

        public long? SsoIssuerCode { get; set; }

        public static ResultBaseUser Create(ResponseBaseUser data)
        {
            if (data == null)
                return null;

            return new ResultBaseUser()
            {
               Id = data.Id,
               SsoIssuerCode = data.SsoIssuerCode
            };
        }

    }
}
