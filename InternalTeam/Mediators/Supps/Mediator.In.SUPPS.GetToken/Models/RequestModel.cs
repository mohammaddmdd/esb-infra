using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.SUPPS.GetToken.Models
{
    public class RequestModel
    {
        public static List<KeyValuePair<string, string>> Create(DispatcherMessage dispatcherMessage)
        {

            var res = new
                List<KeyValuePair<string, string>>();

            var options = dispatcherMessage.ApiOptions;
            string username = options["Esb-In-SuppsUserName"];
            string password = options["Esb-In-SuppsPassword"];
            string grantType = options["Esb-In-SuppsGrantType"];

            res.Add(new KeyValuePair<string, string>("username", username));
            res.Add(new KeyValuePair<string, string>("password", password));
            res.Add(new KeyValuePair<string, string>("grant_type", grantType));

            return res;

        }
    }
}
