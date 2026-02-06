using Mediator.Ex.Ftp.UploadFile.Interfaces;

namespace Mediator.Ex.Ftp.UploadFile.Models
{
    public class InternalRequest: IRequest
    {      
        public string ConnectionName { get; set; }
        public string Host { get; set; }      
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Path { get; set; }
        public string FileName { get; set; }
        public string Content { get; set; }
        public bool? KeepAlive { get; set; }
        public int? ConnectionLimit { get; set; }
        public double? ReadWriteTimeout { get; set; }
    }
}
