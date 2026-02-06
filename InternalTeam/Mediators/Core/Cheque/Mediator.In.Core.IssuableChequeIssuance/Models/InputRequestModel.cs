using Mediator.In.Core.IssuableChequeIssuance.Models.InputRequestModel;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.IssuableChequeIssuance.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// مبلغ
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }

        /// <summary>
        /// شعبه درخواست دهنده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string RequestedBranchCode { get; set; }

        /// <summary>
        /// سپرده دریافت وجه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PayeeDepositNumber { get; set; }

        /// <summary>
        /// شناسه قبض برداشت
        /// </summary>
        public string PayeeDepositBillNumber { get; set; }

        /// <summary>
        /// بابت - مطابق لیست مقادیر مجاز
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CauseTypeCode { get; set; }

        /// <summary>
        /// نوع ذینفع - مطابق لیست مقادیر مجاز
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string HolderType { get; set; }

        /// <summary>
        /// دروجه 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DarVajh { get; set; }

        /// <summary>
        /// سپرده ذینفع
        /// </summary>
        public string AcquireDepositNumber { get; set; }

        /// <summary>
        /// شناسه قبض واریز
        /// </summary>
        public string AcquireDepositBillNumber { get; set; }

        /// <summary>
        /// شبای ذینفع
        /// </summary>
        public string AcquireIban { get; set; }

        /// <summary>
        /// سپرده دریافت کارمزد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CommissionDepositNumber { get; set; }

        /// <summary>
        /// شناسه قبض برداشت جهت دریافت کارمزد
        /// </summary>
        public string CommissionDepositBillNumber { get; set; }

        /// <summary>
        /// نام متقاضی صدور
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ApplicantName { get; set; }

        /// <summary>
        /// نام خانوادگی متقاضی صدور
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ApplicantLastName { get; set; }

        /// <summary>
        /// کد ملی متقاضی صدور
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ApplicantNationalCode { get; set; }

        /// <summary>
        /// کد شهاب متقاضی صدور
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ApplicantShahabCode { get; set; }

        /// <summary>
        /// کد کشور متقاضی صدور
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ApplicantNationalityIsoCode { get; set; }

        /// <summary>
        /// نوع متقاضی صدور
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool ApplicantRealCustomer { get; set; }

        /// <summary>
        /// نام وکیل / نماینده
        /// </summary>
        public string LawyerName { get; set; }

        /// <summary>
        /// نام خانوادگی وکیل / نماینده
        /// </summary>
        public string LawyerLastName { get; set; }

        /// <summary>
        /// کد ملی وکیل / نماینده
        /// </summary>
        public string LawyerNationalCode { get; set; }

        /// <summary>
        /// کد شهاب وکیل / نماینده
        /// </summary>
        public string LawyerShahabCode { get; set; }

        /// <summary>
        /// کد کشور وکیل / نماینده
        /// </summary>
        public string LawyerNationalityIsoCode { get; set; }

        /// <summary>
        /// نوع وکیل / نماینده
        /// </summary>
        public string LawyerRealCustomer { get; set; }

        /// <summary>
        /// شناسه یکتا
        /// </summary>
        public string Identifier { get; set; }

        /// <summary>
        /// شناسه قبض برگشت جهت لغو درخواست صدور
        /// </summary>
        public string ReturnPayeeDepositBillNumber { get; set; }

        /// <summary>
        /// اطلاعات دارندگان 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<InputAcquireInfo> AcquireInfos { get; set; }

        public bool HasAnyAcquireInfos() => AcquireInfos.Any();
    }
}
