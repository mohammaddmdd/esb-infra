using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Options
{
    public class SftpConnectionOptions
    {
        public bool KeepAlive { get; set; }
        public int ConnectionLimit { get; set; }
        public double ReadWriteTimeout { get; set; }
        public bool UsePassive { get; set; }
        public bool UseBinary { get; set; }
        public Dictionary<string, SftpConfigConnectionDetail> Connections { get; set; }

        public void Set(SftpConnectionOptions sftpConnectionOptions)
        {
            Connections = sftpConnectionOptions.Connections;
            ConnectionLimit = sftpConnectionOptions.ConnectionLimit;
            ReadWriteTimeout = sftpConnectionOptions.ReadWriteTimeout;
            UsePassive = sftpConnectionOptions.UsePassive;
            KeepAlive = sftpConnectionOptions.KeepAlive;
            UseBinary = sftpConnectionOptions.UseBinary;
        }
    }

    public class SftpConfigConnectionDetail
    {
        public string Name { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }       
    }
}
