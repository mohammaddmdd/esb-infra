using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Models
{
    public class InputRequestTest
    {
        /// <summary>
        /// شماره سپرده مشتری
        /// </summary>
        public string DepositNumber { get; set; }

        /// <summary>
        /// تاریخ شروع اعتبار
        /// </summary>
        public string StartDate { get; set; }

        /// <summary>
        /// تاریخ سررسید اعتبار
        /// </summary>
        public string EndDate { get; set; }

        /// <summary>
        /// درصد پیش دریافت
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string PrePaymentPercent { get; set; }

        /// <summary>
        /// درصد میان دریافت
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string InterPaymentPercent { get; set; }

        /// <summary>
        /// بخش اقتصادی
        /// </summary>
        public string EconomicalCode { get; set; }

        /// <summary>
        /// کد isic بخش اقتصادی
        /// </summary>
        public string ISICCode { get; set; }

        /// <summary>
        /// شماره بیمه نامه
        /// </summary>
        public string InsuranceNumber { get; set; }

        /// <summary>
        /// تاریخ انقضای بیمه نامه
        /// </summary>
        public string InsuranceExpireDate { get; set; }

        /// <summary>
        /// بهای اعتبار
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string LcProductWorth { get; set; }

        /// <summary>
        /// سپرده مقصد پرداخت
        /// </summary>
        public string DepositNumberInEmployerBank { get; set; }

        /// <summary>
        /// شماره پرفرما
        /// </summary>
        public string PerformaNumber { get; set; }

        /// <summary>
        /// تاریخ  پرفرما
        /// </summary>
        public string PerformaStartDate { get; set; }

        /// <summary>
        /// تاریخ انقضای پرفرما
        /// </summary>
        public string PerformaEndDate { get; set; }

        /// <summary>
        /// محل دریافت کالا (ارسال از)
        /// </summary>
        public string ProductReceivePlace { get; set; }

        /// <summary>
        /// مقصد نهایی کالا
        /// </summary>
        public string TotalDestinationPlace { get; set; }

        /// <summary>
        /// شهر مبدا
        /// </summary>
        public long? StartingCity { get; set; }

        /// <summary>
        /// شهر مقصد
        /// </summary>
        public long? DestinationCity { get; set; }

        /// <summary>
        /// گشایش کننده
        /// </summary>
        public string OpenerAdvisorCode { get; set; }

        /// <summary>
        /// کارگزار
        /// </summary>
        public string AdvisingAdvisorCode { get; set; }

        /// <summary>
        /// شعبه گیرنده
        /// </summary>
        public string ReceiverBranchCode { get; set; }

        /// <summary>
        /// منبع تایید تعهدات
        /// </summary>
        public long? SupplierResourcesId { get; set; }

        /// <summary>
        /// راهنمای تایید
        /// </summary>
        public long? ConfirmInstructionsId { get; set; }

        /// <summary>
        /// ویژگی اعتبار
        /// </summary>
        public long? TraitId { get; set; }

        /// <summary>
        /// دسترسی توسط
        /// </summary>
        public long? AvailableWithId { get; set; }

        /// <summary>
        /// دوره حمل(روز)
        /// </summary>
        public string TransportDays { get; set; }

        /// <summary>
        /// مقررات حاکم
        /// </summary>
        public string UcVersion { get; set; }

        /// <summary>
        /// نوع ذینفع
        /// </summary>
        public string BeneficiaryType { get; set; }

        /// <summary>
        /// نام ذینفع
        /// </summary>
        public string BeneficiaryName { get; set; }

        /// <summary>
        /// نام خانوادگی ذینفع
        /// </summary>
        public string BeneficiaryLastName { get; set; }

        /// <summary>
        /// شماره شبا ذینفع
        /// </summary>
        public string Iban { get; set; }

        /// <summary>
        /// آدرس ذینفع
        /// </summary>
        public string BeneficiaryAddress { get; set; }

        /// <summary>
        /// مدارک لازم جهت معامله اسناد
        /// </summary>
        public string ProducerInfo { get; set; }

        /// <summary>
        /// توضیحات/سایرشرایط
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// جزییات پرداخت مدتدار
        /// </summary>
        public string DurablePaymentDetails { get; set; }

        /// <summary>
        /// جزییات هزینه ها
        /// </summary>
        public string CostsDetail { get; set; }

        /// <summary>
        /// شرح کالا
        /// </summary>
        public string ProductDescription { get; set; }

        /// <summary>
        /// درصد ضمانت
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string GuaranteePercent { get; set; }

        /// <summary>
        /// شماره مشتری ضامن
        /// </summary>
        public string GuarantorCustomerNumber { get; set; }

        /// <summary>
        /// کد ملی ذینفع
        /// </summary>
        public string NationalCode { get; set; }

        /// <summary>
        /// شماره پرونده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CreditNumber { get; set; }
    }
}