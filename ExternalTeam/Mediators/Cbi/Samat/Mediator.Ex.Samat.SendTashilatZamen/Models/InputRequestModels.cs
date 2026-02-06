using Mediator.Ex.Samat.SendTashilatZamen.Models.SubModels;

namespace Mediator.Ex.Samat.SendTashilatZamen.Models
{
    public class InputRequest
    {
        /// <summary>
        /// کد بانک
        /// </summary>        
        public string BankCode { get; set; }

        /// <summary>
        /// کد شعبه
        /// </summary>        
        public string ShobeCode { get; set; }

        /// <summary>
        /// شماره درخواست تسهيلات
        /// </summary>        
        public string RequestNum { get; set; }

        /// <summary>
        /// درصد ضمانت
        /// </summary>        
        public string ZmntPrcnt { get; set; }

        /// <summary>
        /// مشتری
        /// </summary>        
        public CustomerInputRequest Customer { get; set; }        
    }
}
