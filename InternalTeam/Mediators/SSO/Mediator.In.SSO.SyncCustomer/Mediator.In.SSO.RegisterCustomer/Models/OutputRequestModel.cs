using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.SSO.RegisterCustomer.Models
{
    public class OutputRequestModel
    {
        public static void Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {
            dispatcherMessage.UrlEncodeParams = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("userCode" , inputRequest.CustomerNumber ),
                        new KeyValuePair<string, string>("accountType" , inputRequest.AccountType),
                        new KeyValuePair<string, string>("loginMethodSubType", inputRequest.LoginMethodSubType),
                        new KeyValuePair<string, string>("branchUser" , inputRequest.BranchUser),
                        new KeyValuePair<string, string>("branchCode" , inputRequest.BranchCode),
                        new KeyValuePair<string, string>("branchAddress", inputRequest.BranchAddress),
                        new KeyValuePair<string, string>("addUnlimitedUser" , inputRequest.AddUnlimitedUser.ToString()),
                        new KeyValuePair<string, string>("mobileNumber" , inputRequest.MobileNumber),
                        new KeyValuePair<string, string>("username", inputRequest.UserName),
                        new KeyValuePair<string, string>("otp", inputRequest.Otp),
                        new KeyValuePair<string, string>("tokenSerialNumber", inputRequest.TokenSerialNumber),
                        new KeyValuePair<string, string>("otpValue", inputRequest.OtpValue)
                    };
        }
    }
}
