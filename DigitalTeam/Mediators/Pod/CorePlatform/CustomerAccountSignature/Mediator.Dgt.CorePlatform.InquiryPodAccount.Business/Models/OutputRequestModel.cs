using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.CorePlatform.InquiryPodAccount.Business.Models
{
    public class OutputRequest
    {
        /// <summary>
        /// شماره شبای پادی
        /// </summary>
        public string Sheba { get; set; }
        /// <summary>
        /// شماره حساب پادی
        /// </summary>
        public string DepositNumber { get; set; }
        /// <summary>
        /// شماره کارت پادی
        /// </summary>
        public string CardNumber { get; set; }
        /// <summary>
        /// شناسه کاربر در پاد
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// شماره موبایل تایید شده کاربر در پاد
        /// </summary>
        public string CellphoneNumber { get; set; }
        /// <summary>
        /// لی تایید شده کاربر در پاد
        /// </summary>
        public string NationalCode { get; set; }

        /// <summary>
        /// مبلغ
        /// </summary>
        public string Amount { get; set; }

        /// <summary>
        /// شناسه منحصر به فرد سرویس
        /// </summary>
        public string RequestUUId { get; set; }

        /// <summary>
        /// کد شعبه
        /// </summary>
        public string BranchCode { get; set; }

        /// <summary>
        /// توکن
        /// </summary>
        public string Token { get; set; }

        public static OutputRequest Create(InputRequest data)
        {
            if (data == null)
                return null;

            return new OutputRequest()
            {
               Sheba = data.Iban
            };
        }
    }
}
