using Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> CreateRequest(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>
            {
                new("date", inputRequest.EndDate.ToSafeString())
            };



            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "userId", inputRequest.UserId.ToSafeString());
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "nationalCode", inputRequest.NationalCode);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "cellPhoneNumber", inputRequest.CellPhoneNumber);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "depositNumber", inputRequest.DepositNumber);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "username", inputRequest.Username);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "canUseForCms", inputRequest.CanUseForCms.ToSafeString());
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "name", inputRequest.Name);

            CommonHelper.AddOnNotNull(urlEncodedParams, "guildCode", inputRequest.GuildCodes);
            CommonHelper.AddOnNotNull(urlEncodedParams, "businessId", inputRequest.BusinessIds);
            CommonHelper.AddOnNotNull(urlEncodedParams, "productId", inputRequest.ProductIds);


            return urlEncodedParams;
        }
    }
}
