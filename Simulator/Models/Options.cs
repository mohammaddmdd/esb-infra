using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Simulator.Models
{
    public class Options
    {
        public List<Service> Services { get; set; }
    }

    public class Condition
    {
        public string Place { get; set; }
        public string ComparisonMethod { get; set; }
        public string Value { get; set; }
        public string Operator { get; set; }
        public string HeaderName { get; set; }
        public List<Condition> Conditions { get; set; }

    }

    public class Service
    {
        public List<Condition> Conditions { get; set; }
        public string RequestedPath { get; set; }
        public string RequestSoapAction { get; set; }
        //public string[] RequestedContent { get; set; }
        //public Operator Operator { get; set; }
        //public string RequestedHeaderName { get; set; }
        //public string RequestedHeaderValue { get; set; }
        public string ResponseBody { get; set; }
        public Dictionary<string,string> ResponseHeaders { get; set; } = new Dictionary<string, string>();
        public string ContentType { get; set; }
        public HttpStatusCode HttpStatusCode { get; set; }
        public bool IsSuccessStatusCode { get; set; }
    }

    //public enum Operator
    //{
    //    Equal,
    //    ContainsAny,
    //    ContainsAll
    //}
}
