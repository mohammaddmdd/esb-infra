using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Options
{
    public class MailConnectionOptions
    {
        public bool KeepAlive { get; set; }
        public int ConnectionLimit { get; set; }
        public double ReadWriteTimeout { get; set; }
        public Dictionary<string, MailConfigConnectionDetail> Connections { get; set; }


        public void Set(MailConnectionOptions mail)
        {
            KeepAlive = mail.KeepAlive;
            ConnectionLimit = mail.ConnectionLimit;
            ReadWriteTimeout = mail.ReadWriteTimeout;
            Connections = mail.Connections;
        }

    }

    public class MailConfigConnectionDetail
    {
        public string Name { get; set; }
        public string MailFrom { get; set; }
        public string SmtpHost { get; set; }
        public bool UseSsl { get; set; }
        public int Port { get; set; }      
        public string Password { get; set; }
    }
}
