using Mediator.Ex.Newspaper.AddNationalId.Calculate.AddNationalId.Order.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using RequestBody=Mediator.Ex.Newspaper.AddNationalId.Calculate.AddNationalId.Order.Models.SubModels.Body;

namespace Mediator.Ex.Newspaper.AddNationalId.Calculate.AddNationalId.Order.Models;

public class OutputRequest
{
    public string Kind { get; set; }

    public string Body { get; set; }

    public ClientData ClientData { get; set; }

    public string IpAddress { get; set; }


    public static OutputRequest Create(ClientData clientData,string inputRequest, int? clientId, string requestId, string kind, string ipAddress,string callbackUrl)
    {
        if ( string.IsNullOrWhiteSpace(kind))
            return null;

        return new OutputRequest
        {
            Kind = kind,
            Body = RequestBody.Create(inputRequest,clientId,requestId,callbackUrl).ToSafeJson(),
            ClientData = clientData,
            IpAddress = ipAddress,
                           
        };
    }

}
