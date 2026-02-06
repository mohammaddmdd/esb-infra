using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ResultMessage.Command
{
    public class InsertOrUpdateResultMessageCommand
    {
        [Display(Name = "RsCode")]
        [Required(ErrorMessage = "مقدار اجباری است")]
        public int RsCode { get; set; }

        [Display(Name = "Title")]
        [Required(ErrorMessage = "مقدار اجباری است")]
        [StringLength(200, ErrorMessage = "حداکثر طول")]
        public string Title { get; set; }

        [Display(Name = "FaMessage")]
        [Required(ErrorMessage = "مقدار اجباری است")]
        [StringLength(4000, ErrorMessage = "حداکثر طول")]
        public string FaMessage { get; set; }

        [Display(Name = "EnMessage")]
        [Required(ErrorMessage = "مقدار اجباری است")]
        [StringLength(4000, ErrorMessage = "حداکثر طول")]
        public string EnMessage { get; set; }
    }
}
