using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.CorePlatform.InquiryPodAccount.Business.Models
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
