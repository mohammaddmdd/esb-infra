using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System.ComponentModel.DataAnnotations;
using ServiceBus.Dashboard.Api.SharedModel.CustomValidations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models
{
    public abstract class BaseHeaderUpdateDTO
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        public int Id { get; set; }

        [StringLength(255, MinimumLength = 1, ErrorMessage = "StringLength")]
        [RequireHeaderOutgoingName(ErrorMessage = "ValueIsRequied")]
        public string OutgoingName { get; set; }

        [Required(ErrorMessage = "ValueIsRequied")]
        public EntityStatus EntityStatus { get; set; }

        public bool IsActive { get; set; }
    }

    public class StaticHeaderUpdateDTO : BaseHeaderUpdateDTO
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        public string Value { get; set; }
    }

    public class TransformHeaderUpdateDTO : BaseHeaderUpdateDTO
    {
        [StringLength(255, MinimumLength = 1, ErrorMessage = "StringLength")]
        [Required(ErrorMessage = "ValueIsRequied")]
        public string IncomingName { get; set; }
        public HeaderType HeaderType { get; set; }
    }

    public class SystemHeaderUpdateDTO : BaseHeaderUpdateDTO
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        public SystemHeaderType SystemHeaderType { get; set; }
    }
}