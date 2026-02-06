using Mediator.Dgt.Pod.SSO.AddThings.Models.ResponseModels;

namespace Mediator.Dgt.Pod.SSO.AddThings.Models.ResultModels
{
    public class ResultThingShareUserIdentity
    {
        public string UserIdentity { get; set; }

        public string UserIdentityType { get; set; }

        public static ResultThingShareUserIdentity Create(ResponseThingShareUserIdentity data)
        {
            if (data == null)
                return null;

            return new ResultThingShareUserIdentity()
            { 
                UserIdentity = data.UserIdentity,
                UserIdentityType = data.UserIdentityType
            };
        }
    }
}
