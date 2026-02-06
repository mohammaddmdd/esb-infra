using MailKit.Net.Smtp;
using Microsoft.Extensions.Logging;
using MimeKit;
using ServiceBus.ApiGateway.Core.Business.Interfaces.MailRequest;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Authentication;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Mail
{
    public class MailRequestFactory : IMailRequestFactory
    {
        private readonly ILogger<MailRequestFactory> _logger;
        private readonly MailConnectionOptions _mailConnectionOptions;

        public MailRequestFactory(ILogger<MailRequestFactory> logger, MailConnectionOptions mailConnectionOptions)
        {
            _logger = logger;
            _mailConnectionOptions = mailConnectionOptions;
        }

        public async Task<SmtpClient> Create(IMailRequestModel mailRequest)
        {
            try
            {
                SmtpClient client;
                string mailFrom;
                string smtpHost;
                string password;
                int port;
                bool useSsl;
                var mailConfig = _mailConnectionOptions.Connections.Values.FirstOrDefault(c => c.Name.Equals(mailRequest.ConnectionName, StringComparison.OrdinalIgnoreCase));

                if (mailConfig != null)
                {
                    mailFrom = string.IsNullOrEmpty(mailRequest.From) ? mailConfig.MailFrom : mailRequest.From;
                    smtpHost = string.IsNullOrEmpty(mailRequest.SmtpHost) ? mailConfig.SmtpHost : mailRequest.SmtpHost;
                    password = string.IsNullOrEmpty(mailRequest.Password) ? mailConfig.Password : mailRequest.Password;
                    port = mailRequest.Port == null ? mailConfig.Port : mailRequest.Port.GetValueOrDefault();
                    useSsl = mailRequest.UseSsl == null ? mailConfig.UseSsl : mailRequest.UseSsl.GetValueOrDefault(true);
                }
                else
                {
                    mailFrom = mailRequest.From;
                    smtpHost = mailRequest.SmtpHost;
                    password = mailRequest.Password;
                    port = mailRequest.Port.GetValueOrDefault();
                    useSsl = mailRequest.UseSsl.GetValueOrDefault(true);
                }

                client = new SmtpClient
                {
                    Timeout = Convert.ToInt32(_mailConnectionOptions.ReadWriteTimeout),
                    ServerCertificateValidationCallback = (s, c, h, e) => true,
                    SslProtocols = SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12 | SslProtocols.Tls13 | SslProtocols.Ssl2 | SslProtocols.Ssl3,
                };

                client.AuthenticationMechanisms.Remove("XOAUTH2");
                await client.ConnectAsync(smtpHost, port, useSsl);
                await client.AuthenticateAsync(new NetworkCredential(mailFrom, password));
                return client;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error CreateConnection:{mailRequest.SmtpHost} -- {ex.Message}");
                throw;
            }
        }

        public MimeMessage CreateMessage(IMailRequestModel mailRequest)
        {
            try
            {
                var mailConfig = _mailConnectionOptions.Connections.Values.FirstOrDefault(c => c.Name.Equals(mailRequest.ConnectionName, StringComparison.OrdinalIgnoreCase));

                var message = new MimeMessage();

                var mailFrom = mailConfig != null ? string.IsNullOrEmpty(mailConfig.MailFrom) ? mailRequest.From : mailConfig.MailFrom : mailRequest.From;

                message.From.Add(new MailboxAddress(mailFrom.Split('@')[0], mailFrom));

                foreach (var item in mailRequest.To.NullOrEmpty())
                    message.To.Add(MailboxAddress.Parse(item));

                foreach (var item in mailRequest.Bcc.NullOrEmpty())
                    message.Bcc.Add(MailboxAddress.Parse(item));

                foreach (var item in mailRequest.Cc.NullOrEmpty())
                    message.Bcc.Add(MailboxAddress.Parse(item));

                message.Subject = mailRequest.Subject;

                var builder = new BodyBuilder();
                builder.HtmlBody = mailRequest.Body;

                foreach (var item in mailRequest.Attachments.NullOrEmpty())
                {
                    using var source = new MemoryStream(item.Value);
                    builder.Attachments.Add(item.Key, source);
                }

                message.Body = builder.ToMessageBody();
                return message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error CreateMessage:{mailRequest.ConnectionName} -- {ex.Message}");
                throw;
            }
        }
    }
}
