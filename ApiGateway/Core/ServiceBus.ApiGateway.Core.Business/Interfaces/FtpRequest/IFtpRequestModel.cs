namespace ServiceBus.ApiGateway.Core.Business.Interfaces.FtpRequest
{
    public interface IFtpRequestModel
    {
        string ConnectionName { get; set; }
        string Host { get; set; }
        string UserName { get; set; }
        string Password { get; set; }
        string Path { get; set; }
        string Content { get; set; }
        bool? KeepAlive { get; set; }
        int? ConnectionLimit { get; set; }
        double? ReadWriteTimeout { get; set; }
        string Method { get; set; }
        int? AllowMaximumFileLength { get; set; }
        int? BufferSize { get; set; }
        int? FromByte { get; set; }
    }
}
