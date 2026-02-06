
using System.Collections.Generic;

namespace Simulator.Shared.Models.TemplateModels
{
    public class SahandTemplate
    {
        public List<string> DynamicProps { get; set; }
        public List<string> EncryptedProps { get; set; }
        public List<string> ExceptionHeaders { get; set; }
        public string SharedSecret { get; set; }
        public string Username { get; set; }
        public string MainHost { get; set; }
        public string EndPointUri { get; set; }
    }
}
