using ServiceBus.ApiGateway.Core.Business.Interfaces.MailRequest;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class MailRequestModel : IMailRequestModel
    {
        public string From { get; set; }
        public List<string> To { get; set; }
        public List<string> Bcc { get; set; }
        public List<string> Cc { get; set; }
        public string ConnectionName { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string SmtpHost { get; set; }
        public string Password { get; set; }
        public int? Port { get; set; }
        public double? ConnectionTimeOut { get; set; }
        public bool? UseSsl { get; set; }
        public Dictionary<string, byte[]> Attachments { get; set; }
        public ExtraInfo ExtraInfo { get; set; }

        public MailRequestModel(string from, List<string> to, string subject, string body, string connectionName, string password = null, Dictionary<string, byte[]> attachments = null, double? connectionTimeOut = null, List<string> bcc = null, List<string> cc = null, string smtpHost = null, int? port = null, bool? useSsl = null)
        {
            From = from;
            To = to;
            Subject = subject;
            Body = body;
            ConnectionName = connectionName;
            Password = password;
            Attachments = attachments;
            ConnectionTimeOut = connectionTimeOut;
            Bcc = bcc;
            Cc = cc;
            SmtpHost = smtpHost;
            Port = port;
            UseSsl = useSsl;
        }

        public override string ToString()
        {
            return $"EmailReq ConnectionName:{ConnectionName} -- Host:{SmtpHost}:{Port} -- TimeOut:{ConnectionTimeOut} -- Attachments:{Attachments?.Count} ";
        }

        public static MailRequestModel Create(
            string from,
            List<string> to,
            string subject,
            string body,
            string connectionName,
            string password = null,
            Dictionary<string, byte[]> attachments = null,
            double? connectionTimeOut = null,
            List<string> bcc = null,
            List<string> cc = null,            
            string smtpHost = null,
            int? port = null,
            bool? useSsl = null
            )
        {
            return new MailRequestModel(from, to, subject, body, connectionName, password, attachments, connectionTimeOut, bcc, cc, smtpHost, port, useSsl);
        }
    }
}
