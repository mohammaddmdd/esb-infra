namespace Mediator.Dgt.Pod.CorePlatform.AccountIntegrityWithSign.Order.Models
{
    public class InputRequest
    {

        /// <summary>
        /// شماره سپرده
        /// </summary>
        public string DepositNumber { get; set; }

        /// <summary>
        /// شماره شبا
        /// </summary>
        public string Iban { get; set; }

        /// <summary>
        /// مبلغ
        /// </summary>
        public decimal? Amount { get; set; }

    }
}
