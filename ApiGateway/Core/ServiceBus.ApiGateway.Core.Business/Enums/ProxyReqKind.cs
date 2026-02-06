using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum ProxyReqKind
    {
        HttpRequest = 0,
        QueueRequest = 1,
        DbRequest = 2,
        FtpRequest = 3,
        MailRequest = 4,
        SftpRequest = 5,
        KafkaRequest = 6
    }
}
