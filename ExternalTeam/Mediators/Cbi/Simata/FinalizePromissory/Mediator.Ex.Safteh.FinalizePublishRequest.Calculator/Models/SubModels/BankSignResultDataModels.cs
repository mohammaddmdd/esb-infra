namespace Mediator.Ex.Safteh.FinalizePublishRequest.Calculator.Models.SubModels
{
    /// <summary>
    /// ESB Response of BankSign
    /// </summary>
    public class BankSignResultData
    {
        public string Guid { get; set; }
        /// <summary>
        /// شناسه درخواست
        /// </summary>
        public string RequestId { get; set; }
        /// <summary>
        /// اطلاعات امضا
        /// </summary>
        public string SignedData { get; set; }
    }
}
