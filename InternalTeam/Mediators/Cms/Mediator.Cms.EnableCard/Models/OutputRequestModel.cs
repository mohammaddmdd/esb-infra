using Mediator.Cms.EnableCard.Shared;

namespace Mediator.Cms.EnableCard.Models
{
    public class OutputRequestModel
    {
        public static Dictionary<string, string> Create(InputRequestModel inputRequest, string username, string password)
        {
            var result = new Dictionary<string, string>();

            result.Add("userName", username);
            result.Add("password", password);
            result.Add("serviceName", Consts.ServiceName);
            result.Add("cardPAN", inputRequest.CardNumber);
            result.Add("clientType", inputRequest.ClientType);
            result.Add("feePayType", inputRequest.FeePayType);
            result.Add("feeDepositNumber", inputRequest.FeeDepositNumber);
            result.Add("deviceIP", inputRequest.DeviceIP);
            result.Add("terminalId", inputRequest.TerminalId);
            result.Add("terminalTypeCode", inputRequest.TerminalTypeCode);

            return result;
        }
    }
}