using Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Sso.GetBlockedIdentity.Models.ResultModels
{
    public class ResultPerformer : ResultBaseUser
    {
        public static ResultPerformer Create(ResponsePerformer data)
        {
            if (data == null)
                return null;

            return new ResultPerformer()
            {
                PreferredUsername = data.PreferredUsername,
                Id = data.Id,
                EmailVerified = data.EmailVerified,
                FamilyName = data.FamilyName,
                GivenName = data.GivenName,
                HasPassword = data.HasPassword,
                NationalCodeVerified = data.NationalCodeVerified,
                PhoneNumberVerified = data.PhoneNumberVerified,
                Picture = data.Picture,
                SerialVerified = data.SerialVerified
            };
        }
    }
}