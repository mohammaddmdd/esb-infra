using Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Helpers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;

namespace Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Models
{
    public class InputRequest
    {
        /// <summary>
        ///کد سازمان مسدود کننده	
        /// </summary>
        public int? Organization { get; set; }

        /// <summary>
        ///شماره نامه  رفع مسدودی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string LetterNumber { get; set; }

        /// <summary>
        ///شماره شبا
        /// </summary>
        public string Iban { get; set; }

        /// <summary>
        ///شماره نامه مسدودی
        /// </summary>
        public string BlockLetterNumber { get; set; }

        /// <summary>
        ///شناسه مسدودی
        /// </summary>
        public string BlockId { get; set; }

        /// <summary>
        ///عنوان نامه
        /// </summary>
        public string LetterTitle { get; set; }

        /// <summary>
        ///تاریخ نامه
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string LetterDate { get; set; }

        /// <summary>
        ///شرح نامه	
        /// </summary>
        public string LetterDescription { get; set; }

        /// <summary>
        ///علت نامه مسدودی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string LetterCause { get; set; }

        /// <summary>
        ///آدرس فایل تصویر نامه
        /// </summary>
        public string LetterFileAddress { get; set; }

        /// <summary>
        ///شناسه یکتا مسدودی
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        ///کد دو رقمی سازمان رفع مسدودی
        /// </summary>
        public int? UnblockOrganization { get; set; }

        /// <summary>
        ///درگاه سرویس گیرنده
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(Pure,Siagh,Pod)=>1194")]
        public string Port { get; set; }

        /// <summary>
        /// کد پیگیری منحصر به فرد در سامانه بانک / موسسه اجرا کننده حکم
        /// </summary>
        public long? TrackingCode { get; set; }

        internal void SetIbanOutputValue(ILogger logger)
        {
            if (!string.IsNullOrWhiteSpace(Iban))
                Iban = Iban.RemoveIBansIR(logger);
        }

        internal void SetLetterTitleDefaultValue()
        {
            if (string.IsNullOrWhiteSpace(LetterTitle))
                LetterTitle = $"رفع مسدودی شماره شبا  {Iban.ToSafeString()} در سیاق";
        }

        internal void SetLetterDateDefaultValue()
        {
            if (string.IsNullOrWhiteSpace(LetterDate))
                LetterDate = DateTime.Now.GetShamsiDateString().AddSlashToDateString();
        }

        internal void SetLetterDescriptionDefaultValue()
        {
            if (string.IsNullOrWhiteSpace(LetterDescription))
                LetterDescription = $"شماره نامه {LetterNumber} به دستور سازمان {Organization.ToSafeString()} شماره شبا {Iban.ToSafeString()}رفع مسدودی گردید";
        }

        internal void SetPortDefaultValue(string defaultPort)
        {
            if (string.IsNullOrWhiteSpace(Port))
                Port = defaultPort;
        }
    }
}
