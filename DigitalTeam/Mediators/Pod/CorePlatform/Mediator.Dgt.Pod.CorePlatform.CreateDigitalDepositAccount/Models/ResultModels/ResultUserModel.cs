using Mediator.Dgt.Pod.CorePlatform.CreateDigitalDepositAccount.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.CreateDigitalDepositAccount.Models.ResultModels
{
    public class ResultUser
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public static ResultUser Create(ResponseUser data)
        {
            if (data == null)
                return null;

            return new ResultUser()
            {
                Id = data.Id,
                Name = data.Name,
                SsoId = data.SsoId,
                SsoIssuerCode = data.SsoIssuerCode
            };
        }
    }
}