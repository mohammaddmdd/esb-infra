using Mediator.Ex.Newspaper.GetPdf.Order.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using RequestBody=Mediator.Ex.Newspaper.GetPdf.Order.Models.SubModels.Body;

namespace Mediator.Ex.Newspaper.GetPdf.Order.Models;

public class OutputRequest
{
    public string Kind { get; set; }

    public string Body { get; set; }

    public ClientData ClientData { get; set; }

    public string IpAddress { get; set; }


    public static OutputRequest Create(ClientData clientData,string nationalId, string code, string requestId, string kind, string ipAddress)
    {
        if ( string.IsNullOrWhiteSpace(kind))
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
