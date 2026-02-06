namespace Mediator.Dgt.Pod.CorePlatform.GetCustomerSignature.Business.Models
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
    }
}
