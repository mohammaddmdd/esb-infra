using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Command
{
    public class CreateSubscriptionCommand
    {
        [Required(ErrorMessage = "انتخاب کلاینت اجباری است")]
        [Range(1, int.MaxValue)]
        public int ModuleId { get; set; }
        [Required(ErrorMessage = "انتخاب ماژول اجباری است")]
        [Range(1, int.MaxValue)]
        public int ClientId { get; set; }
        public bool IsActive { get; set; }
    }
}