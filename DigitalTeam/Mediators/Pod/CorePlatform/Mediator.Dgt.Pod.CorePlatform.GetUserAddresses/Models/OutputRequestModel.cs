using Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Helpers;

namespace Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "offset", inputRequest.Offset.ToString() },
                { "size", inputRequest.Size.ToString() }
            };

            CommonHelper.AddOnNotNull(queryString, "userId", inputRequest.UserId);
            CommonHelper.AddOnNotNull(queryString, "addressId", inputRequest.AddressId);

            return queryString;
        }
    }
}
