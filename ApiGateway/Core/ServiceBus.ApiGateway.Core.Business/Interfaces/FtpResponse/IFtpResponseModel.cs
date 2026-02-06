namespace ServiceBus.ApiGateway.Core.Business.Interfaces.FtpResponse
{
    public interface IFtpResponseModel
    {
        byte[] BodyBytes { get; set; }
        int? BufferSize { get; set; }
        int? FromByte { get; set; }
        bool IsMultipart { get; set; }
        int TotalFileSize { get; set; }
    }
}