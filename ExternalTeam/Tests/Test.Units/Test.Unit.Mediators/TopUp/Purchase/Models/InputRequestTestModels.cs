using Test.Unit.Mediators.TopUp.Purchase.Models.SubModels;

namespace Test.Unit.Mediators.TopUp.Purchase.Models
{
    public class InputRequestTest
    {
        /// <summary>
        /// نام شرکت ارائه دهنده خدمت
        /// </summary>        
        public int Company { get; set; }

        /// <summary>
        /// نوع عملیات
        /// </summary>
        public int? Action { get; set; }

        /// <summary>
        /// شناسه یکتا تراکنش
        /// </summary>       
        public string TransactionId { get; set; }

        /// <summary>
        /// شماره تلفن همراه
        /// </summary>        
        public string MobileNumber { get; set; }

        /// <summary>
        /// مبلغ
        /// </summary>        
        public long Amount { get; set; }

        /// <summary>
        /// شناسه یکتا تراکنش شارژ
        /// </summary>       
        public string ReferenceId { get; set; }

        /// <summary>
        /// نوع اپراتور
        /// </summary>       
        public string ProductId { get; set; }

        /// <summary>
        /// کدملی
        /// </summary>       
        public string NationalCode { get; set; }

        public EbtekarDataInputTest Ebtekar { get; set; }        
    }
}
