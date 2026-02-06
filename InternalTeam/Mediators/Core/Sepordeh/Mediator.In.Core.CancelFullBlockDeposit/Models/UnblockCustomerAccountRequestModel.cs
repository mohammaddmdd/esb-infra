using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.CancelFullBlockDeposit.Models
{
    public class UnblockCustomerAccountRequestModel
    {
        public UnblockCustomerAccountRequestModel(InputRequestModel inputRequestModel)
        {
            Organization = inputRequestModel.OrganizationCode.ToSafeInt();
            LetterNumber = inputRequestModel.LetterNumber;
            Iban = inputRequestModel.Iban;
            BlockLetterNumber = inputRequestModel.RelatedLetterNumber;
            LetterTitle = inputRequestModel.LetterTitle;
            LetterDate = inputRequestModel.LetterDate;
            LetterDescription = inputRequestModel.LetterContext;
            LetterCause = inputRequestModel.LetterCauseCode;
            LetterFileAddress = inputRequestModel.LetterFileAddress;
            TransactionId = inputRequestModel.TransactionId;
            Port = inputRequestModel.Port.ToSafeString();
        }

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
    }
}
