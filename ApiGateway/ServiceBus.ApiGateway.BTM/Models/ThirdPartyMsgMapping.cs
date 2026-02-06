using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.BTM.Models
{
    [Table("ThirdPartyMsgMappings", Schema="dbo")]
    public class ThirdPartyMsgMapping
    {
        [Key]
        [MaxLength(50)]
        public string SourceName { get; set; }

        [Key]
        [MaxLength(50)]
        public string SourceRsCode { get; set; }

        [Required]
        public int IPGRsCode { get; set; }

    }
}
