using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ThirdPartyMsgMapping
    {
        [Key]
        public string SourceName { get; set; }
        [Key]
        public string SourceRsCode { get; set; }
        [Required]
        public int IPGRsCode { get; set; }
        [ForeignKey("IPGRsCode")]
        public ResultMessage ResultMessage { get; set; }

    }
}
