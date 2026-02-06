using Mediator.Dgt.Pod.SSO.AddRateLimit.Models.ResponseModels;

namespace Mediator.Dgt.Pod.SSO.AddRateLimit.Models.ResultModels
{
    public class ResultUser
    {
        public bool? EmailVerified { get; set; }

        public string FamilyName { get; set; }

        public string GivenName { get; set; }

        public bool? HasPassword { get; set; }

        public long? Id { get; set; }

        public bool? NationalcodeVerified { get; set; }

        public string PhoneNumber { get; set; }

        public bool? PhoneNumberVerified { get; set; }

        public string PreferredUsername { get; set; }

        public bool? SerialVerified { get; set; }

        public string Picture { get; set; }

        public bool? NationalCodeSerialVerified { get; set; }

        public bool? PhysicalVerified { get; set; }

        public static ResultUser Create(ResponseUser data)
        {
            if (data == null)
                return null;

            return new ResultUser()
            {
                EmailVerified = data.EmailVerified,
                FamilyName = data.FamilyName,
                GivenName = data.GivenName,
                HasPassword = data.HasPassword,
                Id = data.Id,
                PhoneNumberVerified = data.PhoneNumberVerified,
                PhoneNumber = data.PhoneNumber,
                NationalcodeVerified = data.NationalcodeVerified,
                PreferredUsername = data.PreferredUsername,
                SerialVerified = data.SerialVerified,
                Picture = data.Picture,
                NationalCodeSerialVerified = data.NationalCodeSerialVerified,
                PhysicalVerified = data.PhysicalVerified
            };
        }
    }
}
