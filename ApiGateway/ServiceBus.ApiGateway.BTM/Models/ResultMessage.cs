using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Models
{
    [Table("ResultMessages", Schema="dbo")]
    public class ResultMessage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int RsCode { get; set; }
        [Required]
        [MaxLength(4000)]
        public string FaMessage { get; set; }
        [Required]
        [MaxLength(4000)]
        public string EnMessage { get; set; }
        [Required]
        [MaxLength(200)]
        public string Title { get; set; }
    }
}
