
namespace Mediator.Ex.Ftp.UploadFile.Interfaces
{
    public interface IRequest
    {
        string ConnectionName { get; set; }
        string Host { get; set; }
        string UserName { get; set; }
        string Password { get; set; }
        string Path { get; set; }
        string FileName { get; set; }
        string Content { get; set; }
        bool? KeepAlive { get; set; }
        int? ConnectionLimit { get; set; }
        double? ReadWriteTimeout { get; set; }
    }
}
