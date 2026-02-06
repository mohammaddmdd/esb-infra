
namespace Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Models
{
    public class InputRequestTest
    {
        /// <summary>
        /// شناسه صیاد چک 
        /// </summary>        
        public string SayadId { get; set; }

        /// <summary>
        /// کد شناسایی دارنده چک
        /// </summary>        
        public string IdCode { get; set; }

        /// <summary>
        /// نوع کد شناسایی
        /// </summary>        
        public int IdType { get; set; }

        /// <summary>
        /// نوع چک
        /// </summary>        
        public int ChequeType { get; set; }
    }
}
