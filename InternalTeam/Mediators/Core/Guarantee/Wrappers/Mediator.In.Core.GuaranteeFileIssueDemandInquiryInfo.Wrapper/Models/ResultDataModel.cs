namespace Mediator.In.Core.GuaranteeFileIssueDemandInquiryInfo.Wrapper.Models
{
    public class ResultDataModel
    {
        public string DemandIdentifier { get; set; }
        public string DemandStatus { get; set; }
        public string DemandLastReturnCode { get; set; }
        public string GuaranteeFileNumber { get; set; }
        public string GuaranteeFileStatus { get; set; }
        public string GuaranteeFileIssueDate { get; set; }
        public string GuaranteeFileExpireDate { get; set; }
        public string SepamCode { get; set; }
        public string CustomId { get; set; }    
    }
}
