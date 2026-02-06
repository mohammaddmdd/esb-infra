using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.AddThings.Models
{
    public class InputRequest
    {
        /// <summary>
        /// نام دلخواه برای موجودیت مورد نظر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Name { get; set; }

        /// <summary>
        /// متن دلخواهی برای موجودیت
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// نوع موجودیت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Type { get; set; }

        /// <summary>
        /// شرح یا توضیح مربوط به موجودیت مورد نظر
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// هرگونه اطلاعات بیشتر در مورد موجودیت تعریف شده
        /// </summary>
        public string Metadata { get; set; }

        /// <summary>
        /// کاربر مالک
        /// </summary>
        public string Owner { get; set; }

        /// <summary>
        /// نوع مشخصه کاربر مالک
        /// </summary>
        public string OwnerType { get; set; }

        /// ایجاد کننده موجودیت
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// نوع  مشخصه ایجاد کننده موجودیت
        /// </summary>
        public string CreatorType { get; set; }

        /// <summary>
        /// امكان فعال یا غیرفعال بودن موجودیت
        /// </summary>
        public bool? Active { get; set; }

        /// <summary>
        /// قابلیت اشتراک گذاری موجودیت 
        /// </summary>
        public List<string> ShareUserIdentity { get; set; }

        /// <summary>
        /// نوع تخصیص به کاربر جهت اشتراک گذاری موجودیت
        /// </summary>
        public string ShareUserIdentityType { get; set; }
    }
}