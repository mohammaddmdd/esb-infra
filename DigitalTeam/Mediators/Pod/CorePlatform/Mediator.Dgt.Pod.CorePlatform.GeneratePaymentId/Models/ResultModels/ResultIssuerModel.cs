using Mediator.Dgt.Pod.CorePlatform.GeneratePaymentId.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GeneratePaymentId.Models.ResultModels
{
    internal class ResultIssuer
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public string ProfileImage { get; set; }

        internal static ResultIssuer Create(ResponseIssuer data)
        {
            if (data == null)
                return null;

            return new ResultIssuer
            {
                Id = data.Id,
                Name = data.Name,
                SsoId = data.SsoId,
                SsoIssuerCode = data.SsoIssuerCode,
                ProfileImage = data.ProfileImage,
            };
        }
    }
}
