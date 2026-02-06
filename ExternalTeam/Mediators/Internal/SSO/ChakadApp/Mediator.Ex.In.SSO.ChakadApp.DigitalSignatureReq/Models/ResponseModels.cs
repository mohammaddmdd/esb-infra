using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.In.SSO.ChakadApp.DigitalSignatureReq.Models;

public class Response
{
    public int RsCode { get; set; }

    public string Message { get; set; }

    public bool IsSuccess { get; set; }

    public List<ErrorItem> ErrorList { get; set; }
}
