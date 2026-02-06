using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace Mediator.Ex.Pod.PodPublicEntity.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Hash { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]

        public string Expiration { get; set; }

        public string Password { get; set; }

        public bool? UniqueLink { get; set; }

        public void CalculatePropsValue()
        {
            if (UniqueLink == null)
                UniqueLink = false;
        }

        internal void ValidateRequest()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (UniqueLink == true && !string.IsNullOrEmpty(Password))
                errorList.Add(new ErrorItemWithValue { Code = 3211, ParamName = "Password", ParamPath = "Password", Values = new List<object> { Password } });

            string[] formats = { "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd" };
            if (!DateTime.TryParseExact(Expiration, formats, new CultureInfo("en-US"), DateTimeStyles.None, out _))
                errorList.Add(new ErrorItemWithValue { Code = 1207, ParamName = "Expiration", ParamPath = "Expiration", Values = new List<object> { Expiration } });

            if (errorList.Any())
                throw new MediatorException("InvalidRequest", 1038, errorList);
        }
    }
}
