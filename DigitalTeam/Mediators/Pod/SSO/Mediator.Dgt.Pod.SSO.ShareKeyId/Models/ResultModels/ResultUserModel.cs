using Mediator.Dgt.Pod.SSO.ShareKeyId.Models.ResponseModels;

namespace Mediator.Dgt.Pod.SSO.ShareKeyId.Models.ResultModels
{
    public class ResultUser
    {
        public string UserName { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public long? Id { get; set; }

        public string Picture { get; set; }

        public static ResultUser Create(ResponseUser data)
        {
            if (data == null)
                return null;

            return new ResultUser()
            {
                Id = data.Id,
                FirstName = data.GivenName,
                LastName = data.FamilyName,
                UserName = data.PreferredUsername,
                Picture = data.Picture
            };
        }
    }
}
