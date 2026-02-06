namespace Mediator.Ex.TopUpGeneral.Purchase.Models.SubModels
{
    public class ResponseData
    {
        #region Ebtekar

        /// <summary>
        /// شماره خرید که برای رهگیری فرآیند شارژ مستقیم مورد استفاده قرار میگیرد
        /// </summary>
        public string SaleID { get; set; }

        /// <summary>
        /// اپراتور
        /// </summary>       
        public string Operator { get; set; }

        #endregion


        #region Parsian

        /// <summary>
        /// شناسه تراکنش
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// تاریخ و زمان تراکنش
        /// </summary>       
        public string TransactionDate { get; set; }

        #endregion
    }
}
