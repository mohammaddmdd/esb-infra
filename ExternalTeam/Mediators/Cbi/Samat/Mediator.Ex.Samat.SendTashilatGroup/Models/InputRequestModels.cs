using Mediator.Ex.Samat.SendTashilatGroup.Models.SubModels;

namespace Mediator.Ex.Samat.SendTashilatGroup.Models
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
        /// مشتری
        /// </summary>        
        public CustomerInputRequest Customer { get; set; }

        /// <summary>
        /// نوع تسهيلات گروهي
        /// </summary>        
        public string TasGrpType { get; set; }        
    }
}
