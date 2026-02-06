using Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Models.ResultModels
{
    public class ResultIssuer
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public string ProfileImage { get; set; }

        public static ResultIssuer Create(ResponseIssuer data)
        {
            if (data == null)
                return null;

            return new ResultIssuer()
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
