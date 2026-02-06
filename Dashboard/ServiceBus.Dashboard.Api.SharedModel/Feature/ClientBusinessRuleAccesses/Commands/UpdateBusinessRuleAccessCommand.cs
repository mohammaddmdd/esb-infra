using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ClientBusinessRuleAccesses.Commands
{
    public class UpdateClientBusinessRuleAccessCommand
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "ValueIsRequied")]
        public int ParentId { get; set; }

        [Required(ErrorMessage = "انتخاب کلاینت تابعه اجباری است")]
        [Range(1, int.MaxValue)]
        public int ChildId { get; set; }

        [Required(ErrorMessage = "ValueIsRequied")]
        public bool CanCreate { get; set; } = false;

        [Required(ErrorMessage = "ValueIsRequied")]
        public bool CanRead { get; set; } = false;

        [Required(ErrorMessage = "ValueIsRequied")]
        public bool CanUpdate { get; set; } = false;
        [Required(ErrorMessage = "ValueIsRequied")]
        public bool CanUpdateMetaData { get; set; } = false;

        [Required(ErrorMessage = "ValueIsRequied")]
        public bool CanDelete { get; set; } = false;

    }
}