using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ResultMessage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int RsCode { get; set; }
        public string FaMessage { get; set; }
        public string EnMessage { get; set; }
        public string Title { get; set; }
        public List<ThirdPartyMsgMapping> ThirdPartyMsgMappings { get; set; }
    }
}
