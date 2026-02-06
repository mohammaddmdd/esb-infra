using ServiceBus.ApiGateway.Core.Business.Interfaces.FtpResponse;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class FtpResponseModel : IFtpResponseModel
    {
        public byte[] BodyBytes { get; set; }
        public int? BufferSize { get; set; }
        public int? FromByte { get; set; }
        public bool IsMultipart { get; set; }
        public int TotalFileSize { get; set; }
    }
}
