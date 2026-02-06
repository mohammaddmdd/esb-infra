using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.Dashboard.Api.SharedModel.CustomValidations;
using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Customers.Commands
{
    public class UpdateCustomerClientCommand
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(100, ErrorMessage = "MaxLength")]
        [Display(Name = "Name")]
        public string Name { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        [Display(Name = "ApiKey")]
        [ValidGuid(ErrorMessage = "InvalidValue")]
        public string ApiKey { get; set; }
        [Display(Name = "PublicKey")]
        //[Required(ErrorMessage = "ValueIsRequied")]
        [RSAKey(ErrorMessage = "InvalidValue")]
        public string PublicKey { get; set; }

        [Display(Name = "CryptographyResponsePublicKey")]
        [RSAKey(ErrorMessage = "InvalidValue")]
        public string CryptographyResponsePublicKey { get; set; }
        public bool IsEnabled { get; set; }
        public EntityStatus EntityStatus { get; set; }
        public string Nickname { get; set; }
        public string Password { get; set; }
        public string PasswordMain { get; set; }
        public string ValidAccounts { get; set; }
        public string OrganizationCode { get; set; }
        public string SSOClientId { get; set; }
        [Display(Name = "MobileNumber")]
        [MobileNumber(ErrorMessage = "InvalidValue")]
        public string MobileNumber { get; set; }
        public bool SendSms { get; set; }
        public string CIFStaticPassword { get; set; }
        public string CIFStaticPasswordMain { get; set; }
        public string BasicAuthUsername { get; set; }
        public string BasicAuthPassword { get; set; }
        public string BasicAuthPasswordMain { get; set; }
        public string BasicAuthGateIndex { get; set; }
        public string BasicAuthGateType { get; set; }
    }
}