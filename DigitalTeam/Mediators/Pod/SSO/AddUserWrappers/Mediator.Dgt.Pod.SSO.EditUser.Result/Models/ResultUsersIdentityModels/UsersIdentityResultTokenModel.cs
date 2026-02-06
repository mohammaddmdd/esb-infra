namespace Mediator.Dgt.Pod.SSO.EditUser.Result.Models.ResultUsersIdentityModels
{
    public class UsersIdentityResultToken
    {
        public string AccessToken { get; set; }

        public long? AccessTokenExpiry { get; set; }

        public string IdToken { get; set; }

        public string RefreshToken { get; set; }
    }
}