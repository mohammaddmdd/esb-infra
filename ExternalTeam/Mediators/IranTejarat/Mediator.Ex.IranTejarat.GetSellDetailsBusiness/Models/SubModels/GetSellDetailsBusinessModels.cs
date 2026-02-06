using System.Xml.Serialization;

namespace Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Models.SubModels
{
    [XmlRoot(ElementName = "GetSellDetails_BusinessResponse", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
    public class GetSellDetailsBusinessResponse
    {
        [XmlElement(ElementName = "AcceptOrRejectDateTime_Miladi", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string AcceptOrRejectDateTime_Miladi { get; set; }

        [XmlElement(ElementName = "AcceptOrRejectDateTime_Shamsi", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string AcceptOrRejectDateTime_Shamsi { get; set; }

        [XmlElement(ElementName = "BarnamehInformation", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public BarnamehInformationResponse BarnamehInformation { get; set; }

        [XmlElement(ElementName = "BuyerIdentity", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string BuyerIdentity { get; set; }

        [XmlElement(ElementName = "BuyerName", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string BuyerName { get; set; }

        [XmlElement(ElementName = "CreateDateTime_Miladi", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string CreateDateTime_Miladi { get; set; }

        [XmlElement(ElementName = "CreateDateTime_Shamsi", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string CreateDateTime_Shamsi { get; set; }

        [XmlElement(ElementName = "Description", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string Description { get; set; }

        [XmlElement(ElementName = "DestPostalCode", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string DestPostalCode { get; set; }

        [XmlElement(ElementName = "DestWarehouseId", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string DestWarehouseId { get; set; }

        [XmlElement(ElementName = "Id", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string Id { get; set; }

        [XmlElement(ElementName = "SellStatusId", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string SellStatusId { get; set; }

        [XmlElement(ElementName = "SellTRDId", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string SellTRDId { get; set; }

        [XmlElement(ElementName = "SellTRDServices", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public object SellTRDServices { get; set; }

        [XmlElement(ElementName = "SellType", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string SellType { get; set; }

        [XmlElement(ElementName = "SellerIdentity", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string SellerIdentity { get; set; }

        [XmlElement(ElementName = "SellerName", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string SellerName { get; set; }

        [XmlElement(ElementName = "SourcePostalCode", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string SourcePostalCode { get; set; }

        [XmlElement(ElementName = "SourceWarehouseId", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string SourceWarehouseId { get; set; }

        [XmlElement(ElementName = "UserSellDateTime_Miladi", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string UserSellDateTime_Miladi { get; set; }

        [XmlElement(ElementName = "UserSellDateTime_Shamsi", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string UserSellDateTime_Shamsi { get; set; }

        [XmlElement(ElementName = "SellerBankID", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string SellerBankID { get; set; }

        [XmlElement(ElementName = "SellerBankName", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string SellerBankName { get; set; }

        [XmlElement(ElementName = "SellerIBANNumber", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string SellerIBANNumber { get; set; }

        [XmlElement(ElementName = "sell_Stuff_BusinessDetailsmodel", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public SellStuffBusinessDetailsResponsemodels SellStuffBusinessDetailsmodels { get; set; }
    }

    [XmlRoot(ElementName = "ObjList", Namespace = "http://schemas.datacontract.org/2004/07/InternalTradeServices.Results")]
    public class ObjList
    {
        [XmlElement(ElementName = "GetSellDetails_BusinessResponse", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public GetSellDetailsBusinessResponse GetSellDetailsBusinessResponse { get; set; }
    }

    [XmlRoot(ElementName = "GetSellDetails_Business_SIResult", Namespace = "http://tempuri.org/")]
    public class GetSellDetailsBusinessSIResult
    {
        [XmlElement(ElementName = "Code", Namespace = "http://schemas.datacontract.org/2004/07/InternalTradeServices.Results")]
        public string Code { get; set; }

        [XmlElement(ElementName = "Key", Namespace = "http://schemas.datacontract.org/2004/07/InternalTradeServices.Results")]
        public string Key { get; set; }

        [XmlElement(ElementName = "ObjList", Namespace = "http://schemas.datacontract.org/2004/07/InternalTradeServices.Results")]
        public ObjList ObjList { get; set; }

        [XmlElement(ElementName = "ResultCode", Namespace = "http://schemas.datacontract.org/2004/07/InternalTradeServices.Results")]
        public string ResultCode { get; set; }

        [XmlElement(ElementName = "ResultMessage", Namespace = "http://schemas.datacontract.org/2004/07/InternalTradeServices.Results")]
        public string ResultMessage { get; set; }

        [XmlElement(ElementName = "TotalCount", Namespace = "http://schemas.datacontract.org/2004/07/InternalTradeServices.Results")]
        public string TotalCount { get; set; }
    }

    [XmlRoot(ElementName = "GetSellDetails_Business_SIResponse", Namespace = "http://tempuri.org/")]
    public class GetSellDetailsBusinessSIResponse
    {
        [XmlElement(ElementName = "GetSellDetails_Business_SIResult", Namespace = "http://tempuri.org/")]
        public GetSellDetailsBusinessSIResult GetSellDetailsBusinessSIResult { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetSellDetails_Business_SIResponse", Namespace = "http://tempuri.org/")]
        public GetSellDetailsBusinessSIResponse GetSellDetailsBusinessSIResponse { get; set; }

        [XmlElement(ElementName = "Fault", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public EnvelopeBodyFault Fault { get; set; }
    }
}
