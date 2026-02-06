using ServiceBus.Dashboard.Api.SharedModel.CustomValidations;
using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Clients.Commands
{
    public class UpdateClientCommand
    {
        [Required(ErrorMessage = "وارد کردن نام اجباری است")]
        [StringLength(100, ErrorMessage = "MaxLength")]
        [Display(Name = "Name")]
        public string Name { get; set; }
        [Required(ErrorMessage = "وارد کردن شناسه اجباری است")]
        [Display(Name = "ApiKey")]
        [ValidGuid(ErrorMessage = "InvalidValue")]
        public string ApiKey { get; set; }
        [Display(Name = "PublicKey")]
        //[Required(ErrorMessage = "ValueIsRequied")]
        [RSAKey(ErrorMessage = "کلید عمومی امضای دیجیتال نامعتبر است")]
        public string PublicKey { get; set; }

        [Display(Name = "CryptographyResponsePublicKey")]
        [RSAKey(ErrorMessage = "کلید عمومی رمزگذاری نامعتبر است")]
        public string CryptographyResponsePublicKey { get; set; }

        public bool IsEnabled { get; set; }
        public string Nickname { get; set; }
        public string Password { get; set; }
        public string ValidAccounts { get; set; }
        public string OrganizationCode { get; set; }
        public string SSOClientId { get; set; }
        public string MobileNumber { get; set; }

        public string BasicAuthUsername { get; set; }
        public string BasicAuthPassword { get; set; }
        public string BasicAuthGateIndex { get; set; }
        public string BasicAuthGateType { get; set; }
        public string CifStaticPassword { get; set; }
    }
}
