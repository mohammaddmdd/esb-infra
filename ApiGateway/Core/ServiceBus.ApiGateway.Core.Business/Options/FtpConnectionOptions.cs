using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Options
{
    public class FtpConnectionOptions
    {
        public bool KeepAlive { get; set; }
        public int ConnectionLimit { get; set; }
        public double ReadWriteTimeout { get; set; }
        public bool UsePassive { get; set; }
        public bool UseBinary { get; set; }
        public Dictionary<string, FtpConfigConnectionDetail> Connections { get; set; }

        public void Set(FtpConnectionOptions ftpConnectionOptions)
        {
            KeepAlive = ftpConnectionOptions.KeepAlive;
            ConnectionLimit = ftpConnectionOptions.ConnectionLimit;
            ReadWriteTimeout = ftpConnectionOptions.ReadWriteTimeout;
            UsePassive = ftpConnectionOptions.UsePassive;
            UseBinary = ftpConnectionOptions.UseBinary;
            Connections = ftpConnectionOptions.Connections;
            Connections = ftpConnectionOptions.Connections;
        }
    }

    public class FtpConfigConnectionDetail
    {        
        public string Name { get; set; }
        public string Host { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }       
    }
}
