using Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "size", inputRequest.Size.ToSafeString() },
                { "offset", inputRequest.Offset.ToSafeString() }
            };

            CommonHelper.AddOnNotNullOrEmpty(queryString, "id", inputRequest.Id.ToSafeString());
            CommonHelper.AddOnNotNullOrEmpty(queryString, "cellPhoneNumber", inputRequest.CellPhoneNumber);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "nationalCode", inputRequest.NationalCode);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "userId", inputRequest.UserId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "username", inputRequest.Username);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "createDateFrom", inputRequest.CreateDateFrom);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "createDateTo", inputRequest.CreateDateTo);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "unblockDateFrom", inputRequest.UnBlockDateFrom);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "unblockDateTo", inputRequest.UnBlockDateTo);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "hash", inputRequest.Hash);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "status", inputRequest.Status);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "paymentTerminalType", inputRequest.PaymentTerminalType);

            return queryString;
        }
    }
}
