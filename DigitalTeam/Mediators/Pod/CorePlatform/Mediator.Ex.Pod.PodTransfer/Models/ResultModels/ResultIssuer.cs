using Mediator.Ex.Pod.PodTransfer.Models.ResponseModels;

namespace Mediator.Ex.Pod.PodTransfer.Models.ResultModels
{
    public class ResultIssuer
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        internal static ResultIssuer Create(ResponseIssuer data)
        {
            if (data == null) return null;

            return new ResultIssuer()
            {
                Id = data.Id,
                Name = data.Name,
                SsoId = data.SsoId,
                SsoIssuerCode = data.SsoIssuerCode,
            };
        }
    }
}
