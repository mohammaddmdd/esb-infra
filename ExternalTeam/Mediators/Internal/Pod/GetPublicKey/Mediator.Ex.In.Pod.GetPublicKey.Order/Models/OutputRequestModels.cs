using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.In.Pod.GetPublicKey.Order.Models
{
    public class OutputRequest
    {
        public List<UserIdentityModel> UserIdentityList { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                UserIdentityList = new List<UserIdentityModel> { UserIdentityModel.Set(inputRequest) }
            };
        }
    }

    public class UserIdentityModel
    {
        public string UserIdentityType { get; set; }

        public string UserIdentity { get; set; }

        public static UserIdentityModel Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new UserIdentityModel
            {
                UserIdentity = inputRequest.Identities.First(),
                UserIdentityType = UserIdentityTypeMapping.GetValue(inputRequest.IdentityType)
            };
        }

        private static readonly Dictionary<int, string> UserIdentityTypeMapping = new Dictionary<int, string>()
           {
                {3 ,"PhoneNumber"},{4 ,"UserName"},{5,"Id"},
           };
    }

}
