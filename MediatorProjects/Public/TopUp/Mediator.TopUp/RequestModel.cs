using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.TopUp
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string ChargeType { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TransactionId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string MobileNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string Amount { get; set; }
        public string TerminalName { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int TerminalType { get; set; }

        public Dictionary<int, string> Terminal
        {
            get
            {
                return new Dictionary<int, string> {
                    { 2, "ATM" },
                    { 3, "Branch" },
                    { 7, "Telephone Bank / IVR" },
                    { 13, "Info Kiosk" },
                    { 14, "POS" },
                    { 59, "Internet" },
                    { 4, "APP" },
                    { 5, "Mobile bank" },
                    { 15, "Applcation Layer" },
                    { 16, "Dealer Portal" },
                    { 6, "USSD" }
                };
            }
        }
    }
}
