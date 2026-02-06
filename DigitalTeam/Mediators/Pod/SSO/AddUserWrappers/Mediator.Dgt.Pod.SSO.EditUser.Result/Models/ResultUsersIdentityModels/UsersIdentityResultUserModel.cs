namespace Mediator.Dgt.Pod.SSO.EditUser.Result.Models.ResultUsersIdentityModels
{
    public class UsersIdentityResultUser
    {
        public string PreferredUsername { get; set; }

        public string GivenName { get; set; }

        public string FamilyName { get; set; }

        public long? Id { get; set; }

        public string Picture { get; set; }

        public bool? PhoneNumberVerified { get; set; }

        public bool? EmailVerified { get; set; }

        public bool? NationalCodeVerified { get; set; }
    }
}