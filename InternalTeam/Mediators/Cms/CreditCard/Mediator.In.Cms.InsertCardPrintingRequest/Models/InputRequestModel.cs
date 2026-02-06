using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Cms.InsertCardPrintingRequest.Models
{
    public class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CardNumber { get; set; }
        public string Address { get; set; }
        public string Description { get; set; }
        public string PostalCode { get; set; }
        public string MobileNumber { get; set; }
        public string BranchCode { get; set; }
        public string ConfirmationCode { get; set; }
        public string StateName { get; set; }
        public string StateCapitalName { get; set; }
        public string CityName { get; set; }
        public string Plaque { get; set; }
        public string Unit { get; set; }
        public string SendCardMethod { get; set; }

    }
}
