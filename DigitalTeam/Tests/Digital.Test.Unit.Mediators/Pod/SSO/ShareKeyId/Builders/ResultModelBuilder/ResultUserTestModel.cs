using Mediator.Dgt.Pod.SSO.ShareKeyId.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId.Builders.ResultModelBuilder
{
    public class ResultUserTest
    {
        public string UserName { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public long? Id { get; set; }

        public string Picture { get; set; }

        public static ResultUserTest Create(ResponseUser data)
        {
            if (data == null)
                return null;

            return new ResultUserTest()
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