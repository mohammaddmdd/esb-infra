using System.Net;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.FtpRequest
{
    public interface IFtpWebRequestFactory
    {
        FtpWebRequest Create(IFtpRequestModel ftpRequest, long? contentLength = null);
    }
}
