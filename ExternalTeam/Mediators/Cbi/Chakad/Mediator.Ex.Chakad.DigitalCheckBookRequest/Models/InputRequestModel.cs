using Mediator.Ex.Chakad.DigitalCheckBookRequest.Models.InputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Ex.Chakad.DigitalCheckBookRequest.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public BookRequest BookRequest { get; set; }

        //[JsonProperty(Required = Required.Always)]
        public Sign Sign { get; set; }

        internal void Validate()
        {
            var errorList = new List<ErrorItem>();
            BookRequest.Validate(errorList);
            if (errorList.Any())
                throw new MediatorException("RequestInvalid", 1038, errorList);
        }
    } 
}
