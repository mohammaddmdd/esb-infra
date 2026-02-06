using Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Models.ResultModels
{
    public class ResultCaller
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public static ResultCaller Create(ResponseCaller data)
        {
            if (data == null)
                return null;

            return new ResultCaller()
            {
                Id = data.Id,
                Name = data.Name,
                SsoId = data.SsoId,
                SsoIssuerCode = data.SsoIssuerCode

            };
        }
    }
}
