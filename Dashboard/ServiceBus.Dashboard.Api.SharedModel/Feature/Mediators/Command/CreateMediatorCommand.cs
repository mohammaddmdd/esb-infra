using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Mediators.Command
{
    public class CreateMediatorCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(500, ErrorMessage = "MaxLength")]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(500, ErrorMessage = "MaxLength")]
        [Display(Name = "NameSpace")]
        public string NameSpace { get; set; }
        public string AttachPath { get; set; }
        public Guid Guid { get; set; }
        public Guid EndpointAddressId { get; set; }
        public string Zone { get; set; }
        public int RequestTimeout { get; set; }
        public bool SkipProviderErrors { get; set; }
        public bool Reversible { get; set; }
        public int MediatorType { get; set; }
        public string UsingVersion { get; set; }
    }
}