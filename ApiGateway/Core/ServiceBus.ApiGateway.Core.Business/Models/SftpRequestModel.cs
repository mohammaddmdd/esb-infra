using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Interfaces.SftpRequest;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class SftpRequestModel : ISftpRequestModel
    {
        public string Host { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public int? Port { get; set; }
        public string FileName { get; set; }
        public string Path { get; set; }        
        public string Content { get; set; }
        public bool? KeepAlive { get; set; }
        public int? ConnectionLimit { get; set; }
        public string ConnectionName { get; set; }
        public double? ReadWriteTimeout { get; set; }
        public Dictionary<string, byte[]> Attachments { get; set; }
        public ExtraInfo ExtraInfo { get; set; }


        public SftpRequestModel(string host, string userName, string password, int port, string connectionName, string path = null, string fileName = null,  string content = null, bool? keepAlive = null, int? connectionLimit = null, double? readWriteTimeout = null, Dictionary<string, byte[]> attachments=null)
        {
            Host = host;
            UserName = userName;
            Password = password;
            Port = port;
            Path = path;
            FileName = fileName;
            Content = content;
            KeepAlive = keepAlive;
            ConnectionLimit = connectionLimit;
            ConnectionName = connectionName;
            ReadWriteTimeout = readWriteTimeout;
            Attachments = attachments;
        }

        public static SftpRequestModel Create(string host, string userName, string password, int port, string connectionName, string path = null, string fileName = null, string content = null, bool? keepAlive = null, int? connectionLimit = null, double? readWriteTimeout = null, Dictionary<string, byte[]> attachments=null)
        {
            return new SftpRequestModel(host, userName, password, port, connectionName, path, fileName, content, keepAlive, connectionLimit, readWriteTimeout, attachments);
        }

        public override string ToString()
        {
            return $"SftpReq SftpConnectionName:{ConnectionName} - Host:{Host} - Path:{Path+FileName} - TimeOut:{ReadWriteTimeout} -- ConnectionLimit:{ConnectionLimit}";
        }
    }
}
