using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.ModernBanking.UnBlockModernUserAccess
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string CustomerNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Username { get; set; }
        //public AuthenticationMethod AuthenticationMethod { get; set; }
        //public Subsystem Subsystem { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int AuthenticationMethod { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Subsystem { get; set; }
        public string Reason { get; set; }

        public string TransactionId { get; set; }


    }
    public enum AuthenticationMethod
    {
        StaticPassword = 1,
        DigitalSignature = 2,
        Otp = 3,
        TwoFactor = 4,
        DigitalCertificate = 5
    }

    public enum Subsystem
    {
        Unknown = 0,
        InternetBank = 1,
        TelephoneBank = 2,
        SmsBank = 3,
        MobileBank = 4,
        EmailBank = 5,
        WebService = 6,
        FinX = 7,
        ThirdPartyBanking = 8
    }
} 