using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResultModels
{
    public class ResultOwner : ResultBaseUser
    {

        public string Name { get; set; }

        public string SsoId { get; set; }


        public static ResultOwner Create(ResponseOwner data)
        {
            if (data == null)
                return null;

            return new ResultOwner()
            {
                Id = data.Id,
                Name = data.Name,
                SsoId = data.SsoId,
                SsoIssuerCode = data.SsoIssuerCode
            };
        }

    }
}
