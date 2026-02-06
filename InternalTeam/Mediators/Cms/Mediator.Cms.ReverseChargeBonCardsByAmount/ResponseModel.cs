using System.Xml.Serialization;

namespace Mediator.Cms.ReverseChargeBonCardsByAmount
{
    public interface IResponse
    {
        string RsCode { get; set; }
        string InputData { get; set; }
        string Message { get; set; }
        string CoreRSCode { get; set; }
    }
    public interface IDechargeDetail
    {
        string CardPAN { get; set; }
        double? Amount { get; set; }
        int ReverseChargeState { get; set; }
        int CardState { get; set; }
        string ErrorMessage { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardsResponseVO")]
    public class SuccessResponseModel : IResponse
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "totalDischargeAmount")]
        public double? TotalDischargeAmount { get; set; }
        [XmlElement(ElementName = "batchId")]
        public long BatchId { get; set; }
        [XmlElement(ElementName = "organizationName")]
        public string OrganizationName { get; set; }
        [XmlElement(ElementName = "organizationCode")]
        public string OrganizationCode { get; set; }
        [XmlArray(ElementName = "resultVO")]
        public List<DechargeDetail> DechargeDetails { get; set; }
    }
    [XmlType("com.fanap.cms.service.valueobjects.response.ReverseChargeBonCardInfo")]
    public class DechargeDetail : IDechargeDetail
    {
        [XmlElement(ElementName = "cardPAN")]
        public string CardPAN { get; set; }
        [XmlElement(ElementName = "amount")]
        public double? Amount { get; set; }
        [XmlElement(ElementName = "reverseChargeState")]
        public int ReverseChargeState { get; set; }
        [XmlElement(ElementName = "trxNumber")]
        public string TrxNumber { get; set; } = "";
        [XmlElement(ElementName = "cardState")]
        public int CardState { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class FailedResponseModel : IResponse
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
    }

}
