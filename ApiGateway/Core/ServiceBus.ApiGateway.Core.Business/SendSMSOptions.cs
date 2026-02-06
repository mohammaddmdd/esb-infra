using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business
{
    public class SendSMSOptions
    {
        public string ServerUrl { get; set; }
        public string ApiKey { get; set; }
        public string SmsType { get; set; }
        public string TerminalType { get; set; }
        public bool SendCIFAuthPasswordSMS { get; set; }
        public string CIFAuthPasswordSMS { get; set; }
        public bool SendCIFStaticPasswordSMS { get; set; }
        public string CIFStaticPasswordSMS { get; set; }
        public bool SendBasicAuthPasswordSMS { get; set; }
        public string BasicAuthPasswordSMS { get; set; }
        public string ResetCodeMessage { get; set; }

        public void Set(SendSMSOptions sendSMSOptions)
        {
            ServerUrl = sendSMSOptions.ServerUrl;
            ApiKey = sendSMSOptions.ApiKey;
            SmsType = sendSMSOptions.SmsType;
            TerminalType = sendSMSOptions.TerminalType;
            SendCIFAuthPasswordSMS = sendSMSOptions.SendCIFAuthPasswordSMS;
            CIFAuthPasswordSMS = sendSMSOptions.CIFAuthPasswordSMS;
            SendCIFStaticPasswordSMS = sendSMSOptions.SendCIFStaticPasswordSMS;
            CIFStaticPasswordSMS = sendSMSOptions.CIFStaticPasswordSMS;
            SendBasicAuthPasswordSMS = sendSMSOptions.SendBasicAuthPasswordSMS;
            BasicAuthPasswordSMS = sendSMSOptions.BasicAuthPasswordSMS;
            ResetCodeMessage = sendSMSOptions.ResetCodeMessage;
        }
    }
}
