namespace Mediator.Dgt.Pod.SSO.EditUser.Result.Models.ResultUsersIdentityModels
{
    public class UsersIdentityResultSocialInfo
    {
        public string Type { get; set; }

        public UsersIdentityResultToken Tokens { get; set; }

        public bool? Main { get; set; }

        public long? Timestamp { get; set; }

        public UsersIdentityResultBpiProfile BpiProfile { get; set; }

        public UsersIdentityResultPodProfile PodProfile { get; set; }
    }
}