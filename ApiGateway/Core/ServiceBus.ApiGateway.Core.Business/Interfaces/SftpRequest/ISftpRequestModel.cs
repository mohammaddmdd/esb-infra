
namespace ServiceBus.ApiGateway.Core.Business.Interfaces.SftpRequest
{
    public interface ISftpRequestModel
    {
        string Host { get; set; }
        string UserName { get; set; }
        string Password { get; set; }
        int? Port { get; set; }
        string Path { get; set; }
        string FileName { get; set; }
        string Content { get; set; }
        bool? KeepAlive { get; set; }
        int? ConnectionLimit { get; set; }
        string ConnectionName { get; set; }
        double? ReadWriteTimeout { get; set; }
    }
}
