using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Helper;
using Microsoft.Extensions.Logging;
namespace Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models
{
    public class InputRequest
    {
        /// <summary>
        ///شماره نامه مسدودی
        /// </summary>
        public string BlockLetterNumber { get; set; }

        /// <summary>
        ///شماره شبا
        /// </summary>
        public string Iban { get; set; }

        /// <summary>
        ///شناسه مسدودی
        /// </summary>
        public string BlockId { get; set; }

        /// <summary>
        ///کد دو رقمی سازمان مسدود کننده	
        /// </summary>
        public int? Organization { get; set; }

        /// <summary>
        ///شناسه یکتا مسدودی
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// کد پیگیری منحصر به فرد در سامانه بانک / موسسه اجرا کننده حکم
        /// </summary>
        public long? TrackingCode { get; set; }

        public void SetOutputIban(ILogger logger)
        {
            if (!string.IsNullOrWhiteSpace(Iban))
                Iban = Iban.RemoveIBansIR(logger);
        }
    }
}
