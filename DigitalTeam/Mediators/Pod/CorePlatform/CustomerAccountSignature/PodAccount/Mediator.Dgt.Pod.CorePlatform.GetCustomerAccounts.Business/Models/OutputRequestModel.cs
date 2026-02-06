namespace Mediator.Dgt.Pod.CorePlatform.GetCustomerAccounts.Business.Models
{
    public class OutputRequest
    {
        /// <summary>
        /// شماره مشتری پاسارگادی
        /// </summary>
        public string CustomerNumber { get; set; }

        /// <summary>
        /// شماره سپرده پادی
        /// </summary>
        public string DepositNumber { get; set; }

        /// <summary>
        /// شناسه کاربر ایجاد کننده
        /// </summary>
        public string CreatorId { get; set; }

        /// <summary>
        /// کد ملی مشتری
        /// </summary>
        public string NationalCode { get; set; }

        /// <summary>
        /// شناسه کاربر
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// کد نوع سپرده
        /// </summary>
        public string AccountTypeCode { get; set; }

        /// <summary>
        /// وضعیت حساب
        /// </summary>
        public string AccountState { get; set; }

        /// <summary>
        /// شماره صفحه
        /// </summary>
        public int? Offset { get; set; }

        /// <summary>
        /// تعداد صفحه
        /// </summary>
        public int? Size { get; set; }

        public static OutputRequest Create(string data)
        {
            if (string.IsNullOrWhiteSpace(data))
                return null;

            return new OutputRequest()
            {
                DepositNumber = data,
                Size = 10

            };
        }

    }
}
