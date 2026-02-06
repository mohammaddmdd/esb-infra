using ServiceBus.ApiGateway.Core.Business.Interfaces.FtpRequest;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class FtpRequestModel : IFtpRequestModel
    {
        public string ConnectionName { get; set; }
        public string Host { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Path { get; set; }
        public string Content { get; set; }
        public bool? KeepAlive { get; set; }
        public int? ConnectionLimit { get; set; }
        public double? ReadWriteTimeout { get; set; }
        public string Method { get; set; }
        public int? AllowMaximumFileLength { get; set; }
        public int? BufferSize { get; set; }
        public int? FromByte { get; set; }
        public byte[] ByteObject { get; set; }
        public ExtraInfo ExtraInfo { get; set; }


        public FtpRequestModel()
        {
        }

        public FtpRequestModel(string content, string connectionName, string path = null, double? readWriteTimeout = null, string host = null, string userName = null, string password = null, bool? keepAlive = null, int? connectionLimit = null, string method = null, int? allowMaximumFileLength = null, int? bufferSize = null, int? fromByte = null)
        {
            ConnectionName = connectionName;
            Host = host;
            UserName = userName;
            Password = password;
            Path = path;
            Content = content;
            KeepAlive = keepAlive;
            ConnectionLimit = connectionLimit;
            ReadWriteTimeout = readWriteTimeout;
            Method = method;
            AllowMaximumFileLength = allowMaximumFileLength;
            BufferSize = bufferSize;
            FromByte = fromByte;
        }

        public override string ToString()
        {
            return $"FtpReq FtpConnectionName:{ConnectionName} - Host:{Host} - Path:{Path} - TimeOut:{ReadWriteTimeout} -- ConnectionLimit:{ConnectionLimit}";
        }

        public static FtpRequestModel Create(string content, string connectionName, string path = null, double? readWriteTimeout = null, string host = null, string userName = null, string password = null, bool? keepAlive = null, int? connectionLimit = null, string method = null, int? allowMaximumFileLength = null, int? bufferSize = null, int? fromByte = null)
        {
            return new FtpRequestModel(content, connectionName, path, readWriteTimeout, host, userName, password, keepAlive, connectionLimit, method, allowMaximumFileLength, bufferSize, fromByte);
        }
    }
}
