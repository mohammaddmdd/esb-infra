using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulatorConvertor.Models
{
    public class Simulat
    {
        public string RequestedPath { get; set; }
        public string RequestSoapAction { get; set; }
        public string ResponseBody { get; set; }
        public string ContentType { get; set; }
        public string HttpStatusCode { get; set; }
        public List<Condition> Conditions { get; set; }
        public Dictionary<string, object> ResponseHeaders { get; set; }
    }
}
