using Mediator.Ex.Newspaper.GetNews.Calculate.Models;
using Mediator.Ex.Newspaper.GetNews.Calculate.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using RequestBody = Mediator.Ex.Newspaper.GetNews.Calculate.Models.SubModels.Body;

namespace Mediator.Ex.Newspaper.GetNews.Calculate.Models
{
    public class OutputRequest
    {
        public string Kind { get; set; }

        public string Body { get; set; }

        public ClientData ClientData { get; set; }

        public string IpAddress { get; set; }


        public static OutputRequest Create(ClientData clientData, string nationalId, string code, string requestId, string kind, string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(kind))
                return null;

            return new OutputRequest
            {
                Kind = kind,
                Body = RequestBody.Create(nationalId, code, requestId).ToSafeJson(),
                ClientData = clientData,
                IpAddress = ipAddress,

            };
        }
    }
}
