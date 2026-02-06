
using Mediator.In.SSO.GetUserLoginLog.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.SSO.GetUserLoginLog.Models
{
    public class OutputRequestModel
    {
        public static Dictionary<string, string> GenerateQueryStringRequest(InputRequestModel inputRequestModel)
        {
            Dictionary<string, string> requestDictionery = new Dictionary<string, string>();

            if (!string.IsNullOrEmpty(inputRequestModel.UserName))
                requestDictionery.Add("username", inputRequestModel.UserName);

            if (!string.IsNullOrEmpty( inputRequestModel.AccountType))
                requestDictionery.Add("accountType", inputRequestModel.AccountType);

            if (!string.IsNullOrEmpty(inputRequestModel.LoginMethodSubType))
                requestDictionery.Add("loginMethodSubType", inputRequestModel.LoginMethodSubType);

            if (!string.IsNullOrEmpty(inputRequestModel.Page))
                requestDictionery.Add("page", inputRequestModel.Page);

            if (!string.IsNullOrEmpty(inputRequestModel.EndDate))
                requestDictionery.Add("endDate", inputRequestModel.EndDate.ToUnixTimestamp().ToSafeString());

            requestDictionery.Add("size", inputRequestModel.Size);
            requestDictionery.Add("startDate", inputRequestModel.StartDate.ToUnixTimestamp().ToSafeString());
            return requestDictionery;
        }
    }
}
