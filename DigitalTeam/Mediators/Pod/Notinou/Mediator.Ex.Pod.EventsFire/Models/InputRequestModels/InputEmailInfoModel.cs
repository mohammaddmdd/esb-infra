using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.Pod.EventsFire.Models.InputRequestModels
{
    public class InputEmailInfo
    {
        /// <summary>
        /// آدرس‌های ایمیل bcc
        /// </summary>
        public List<string> Bcc { get; set; }

        /// <summary>
        /// آدرس‌های ایمیل cc
        /// </summary>
        public List<string> Cc { get; set; }

        /// <summary>
        /// شناسه کانفیگ ایمیل"
        /// </summary>
        public string ConfigId { get; set; }

        /// <summary>
        /// فایلهای پیوست
        /// </summary>
        public List<string> FileHashes { get; set; }

        /// <summary>
        /// محتوایی که به صورت متن ساده فرستاده میشود
        /// </summary>
        public string PlainText { get; set; }

        /// <summary>
        /// عنوان ایمیل
        /// </summary>
        public string Subject { get; set; }             
    }
}
