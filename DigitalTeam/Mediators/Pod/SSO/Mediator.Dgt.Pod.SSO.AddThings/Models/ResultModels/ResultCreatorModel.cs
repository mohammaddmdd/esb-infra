using Mediator.Dgt.Pod.SSO.AddThings.Models.ResponseModels;

namespace Mediator.Dgt.Pod.SSO.AddThings.Models.ResultModels
{
    public class ResultCreator : ResultBaseUser
    {
        public static ResultCreator Create(ResponseCreator data)
        {
            if (data == null)
                return null;

            return new ResultCreator()
            {
                EmailVerified = data.EmailVerified,
                HasPassword = data.HasPassword,
                Id = data.Id,
                NationalCodeVerified = data.NationalCodeVerified,
                PhoneNumberVerified = data.PhoneNumberVerified,
                PreferredUsername = data.PreferredUsername,
                FamilyName = data.FamilyName,
                GivenName = data.GivenName,
                SerialVerified = data.SerialVerified,
                PhysicalVerified = data.PhysicalVerified,
                Picture = data.Picture
            };
        }
    }
}
