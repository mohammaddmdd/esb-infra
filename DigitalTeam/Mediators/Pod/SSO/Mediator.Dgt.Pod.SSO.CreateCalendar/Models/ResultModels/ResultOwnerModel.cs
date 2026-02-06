using Mediator.Dgt.Pod.SSO.CreateCalendar.Models.ResponseModels;

namespace Mediator.Dgt.Pod.SSO.CreateCalendar.Models.ResultModels
{
    public class ResultOwner
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string SsoId { get; set; }

        public long? SsoIssuerCode { get; set; }

        public string ProfileImage { get; set; }

        internal static ResultOwner Create(ResponseOwner data)
        {
            if (data == null)
                return null;

            return new ResultOwner()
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