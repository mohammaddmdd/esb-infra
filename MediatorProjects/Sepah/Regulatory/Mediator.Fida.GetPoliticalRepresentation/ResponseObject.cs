using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace Mediator.Fida.GetPoliticalRepresentation
{
    public class ResponseObject
    {
        public class Country
        {
            public long Id { get; set; }
            public string Persianname { get; set; }
        }

        public class Type
        {
            public long Id { get; set; }
            [JsonProperty(PropertyName = "Type")]
            public string PropType { get; set; }
        }

        public class RootObject
        {
            public string PersianName { get; set; }
            public string LatinName { get; set; }
            public Country Country { get; set; }
            public Type Type { get; set; }
        }
    }
    public class ResponseMessage
    {
        public string Message { get; set; }
    }
}
