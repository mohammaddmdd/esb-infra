using Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Models.ResultModels
{
    public class ResultBlockedIdentity
    {
        public long? Id { get; set; }

        public string PreferredUsername { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public string NationalCode { get; set; }

        public static ResultBlockedIdentity Create(ResponseBlockedIdentity data)
        {
            if (data == null)
                return null;

            return new ResultBlockedIdentity()
            {
                Email = data.Email,
                Id = data.Id,
                NationalCode = data.NationalCode,
                PhoneNumber = data.PhoneNumber,
                PreferredUsername = data.PreferredUsername
            };
        }
    }
}