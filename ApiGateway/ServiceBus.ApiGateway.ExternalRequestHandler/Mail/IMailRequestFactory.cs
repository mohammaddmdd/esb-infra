using System.Threading.Tasks;
using MimeKit;
using ServiceBus.ApiGateway.Core.Business.Interfaces.MailRequest;
using MailKit.Net.Smtp;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Mail
{
    public interface IMailRequestFactory
    {
        Task<SmtpClient> Create(IMailRequestModel mailRequest);
        MimeMessage CreateMessage(IMailRequestModel mailRequest);
    }
}
