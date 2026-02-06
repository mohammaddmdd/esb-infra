namespace Mediator.Ex.Nix.Gomrok.WS94.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره ضمانت نامه گمرک
        /// </summary>
        public string BankGuaranteeNo { get; set; }

        /// <summary>
        /// تاریخ سررسید جدید
        /// </summary>
        public string ExpirationDate { get; set; }

        /// <summary>
        /// شماره حساب ذینفع
        /// </summary>
        public string PayeeAccountNumber { get; set; }

        /// <summary>
        /// کد ملی ضمانت خواه
        /// </summary>
        public string GuarantorNationalNo { get; set; }

        /// <summary>
        /// مبلغ ضمانت نامه
        /// </summary>
        public double? GuaranteeAmount { get; set; }

        /// <summary>
        /// شماره منحصر به فرد سیام 
        /// </summary>
        public string UniqueSEPAMNumber { get; set; }

        /// <summary>
        /// شماره سریال ضمانت از نظر بانک صادر کننده
        /// </summary>
        public string IssuingBankGuaranteeSerialNumber { get; set; }
    }
}
