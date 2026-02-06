using System.Collections.Generic;

namespace Simulator.Shared.Models.TemplateModels
{
    public class ManaTemplate
    {
        public List<string> DynamicProps { get; set; }
        public List<string> EncryptedProps { get; set; }
        public List<string> ExceptionHeaders { get; set; }
        public string Password { get; set; }
        public string Username { get; set; }
        public string MainHost { get; set; }
    }
}
