using Test.Unit.Mediators.Cbi.Samat.SendTashilatGroup.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatGroup.Models
{
    public class InputRequestTest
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
        public CustomerInputRequestTest Customer { get; set; }

        /// <summary>
        /// نوع تسهيلات گروهي
        /// </summary>
        public string TasGrpType { get; set; }
    }
}
