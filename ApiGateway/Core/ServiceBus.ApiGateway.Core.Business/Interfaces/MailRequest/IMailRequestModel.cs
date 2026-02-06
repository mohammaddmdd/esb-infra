using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.MailRequest
{
    public interface IMailRequestModel
    {
        string From { get; set; }
        List<string> To { get; set; }
        List<string> Bcc { get; set; }
        List<string> Cc { get; set; }
        string ConnectionName { get; set; }
        string Subject { get; set; }
        string Body { get; set; }
        string SmtpHost { get; set; }
        string Password { get; set; }
        int? Port { get; set; }        
        double? ConnectionTimeOut { get; set; }
        bool? UseSsl { get; set; }
        Dictionary<string,byte[]> Attachments { get; set; }
    }
}
