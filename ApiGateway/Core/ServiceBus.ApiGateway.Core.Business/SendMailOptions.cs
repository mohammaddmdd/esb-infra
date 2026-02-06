using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business
{
    public class SendMailOptions
    {
        public string ServerUrl { get; set; }
        public string ApiKey { get; set; }
        public string MailFrom { get; set; }
        public string Subject { get; set; }
        public string Password { get; set; }
        public string ConnectionName { get; set; }
        public string ResetCodeMessage { get; set; }

        public void Set(SendMailOptions sendMailOptions)
        {
            ServerUrl = sendMailOptions.ServerUrl;
            ApiKey = sendMailOptions.ApiKey;
            MailFrom = sendMailOptions.MailFrom;
            Subject = sendMailOptions.Subject;
            Password = sendMailOptions.Password;
            ConnectionName = sendMailOptions.ConnectionName;
            ResetCodeMessage = sendMailOptions.ResetCodeMessage;
        }
    }
}