namespace Mediator.Ex.Samat.SendTashilatVasighe.Models
{
    public class InputRequest
    {
        /// <summary>
        /// مبلغ وثیقه
        /// </summary>        
        public string Amount { get; set; }

        /// <summary>
        /// ترتیب
        /// </summary>        
        public string Priority { get; set; }

        /// <summary>
        /// شماره پیگیری
        /// </summary>        
        public string RequestNum { get; set; }

        /// <summary>
        /// کد وثیقه
        /// </summary>       
        public string Type { get; set; }
    }
}
