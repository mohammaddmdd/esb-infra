using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Models.SubModels
{
    public class SellStuffBusinessDetailResult
    {
        [Description("نخفیف")]
        public string Discount { get; set; }

        [Description("شماره سند")]
        public string SellDetailID { get; set; }

        [Description("نوع کالا")]
        public string ProductionType { get; set; }

        [Description("ﮐﺪ ﮔﺮوه ﮐﺎﻻ")]
        public string StuffGroupID { get; set; }

        [Description("ﻋﻨﻮان ﮔﺮوه ﮐﺎﻻ")]
        public string StuffGroupTitle { get; set; }

        [Description("ﮐﺪ ﻃﺒﻘﻪ ﮐﺎﻻ")]
        public string StuffClassID { get; set; }

        [Description("ﻋﻨﻮان ﻃﺒﻘﻪ ﮐﺎﻻ")]
        public string StuffClassTitle { get; set; }

        [Description("ﺷﻨﺎﺳﻪ ﮐﺎﻻ")]
        public string StuffCode { get; set; }

        [Description("ﺷﺮح ﮐﺎﻻ")]
        public string StuffTitle { get; set; }

        [Description("ﮐﺪ واﺣﺪ اﻧﺪازه ﮔﯿﺮي")]
        public string MeasurementUnitID { get; set; }

        [Description("ﻋﻨﻮان واﺣﺪ اﻧﺪازه ﮔﯿﺮي")]
        public string MeasurementUnitTitle { get; set; }

        [Description("ﺗﻌﺪاد")]
        public string StuffCount { get; set; }

        [Description("ﻣﺒﻠﻎ واﺣﺪ")]
        public string Price { get; set; }

        [Description("ﺷﻤﺎره ﺳﻨﺪ")]
        public string SellTRDId { get; set; }

        [Description("ﺷﻤﺎره ﻓﺎﮐﺘﻮر")]
        public string DocNumber { get; set; }

        [Description("ﮐﺪ ﺗﻌﺮﻓﻪ")]
        public string HSCode { get; set; }

        [Description("وزن ﮐﺎﻻﻫﺎ")]
        public string StuffTotalWeight { get; set; }

        [Description("واﺣﺪ وزن ﮐﺎﻻ")]
        public string StuffUnitWeight { get; set; }

        [Description("مالیات")]
        public string VAT { get; set; }

        [Description("ایسیک کال")]
        public string StuffIsic { get; set; }

        public static SellStuffBusinessDetailResult Set(SellStuffBusinessDetailsResponse response)
        {
            if (response == null) return null;

            return new SellStuffBusinessDetailResult
            {
                Discount = response.Discount,
                SellDetailID = response.SellDetail_ID,
                ProductionType = response.Production_Type,
                StuffGroupID = response.StuffGroup_ID,
                StuffGroupTitle = response.StuffGroup_Title,
                StuffClassID = response.StuffClass_ID,
                StuffClassTitle = response.StuffClass_Title,
                StuffCode = response.Stuff_Code,
                StuffTitle = response.Stuff_Title,
                MeasurementUnitID = response.MeasurementUnit_ID,
                MeasurementUnitTitle = response.MeasurementUnit_Title,
                StuffCount = response.Stuff_Count,
                Price = response.Price,
                SellTRDId = response.SellTRDId,
                DocNumber = response.DocNumber,
                HSCode = response.HSCode,
                StuffTotalWeight = response.Stuff_TotalWeight,
                StuffUnitWeight = response.StuffUnitWeight,
                StuffIsic = response.StuffIsic,
                VAT = response.VAT
            };
        }
    }

    [XmlRoot(ElementName = "Sell_Stuff_BusinessDetailsmodel", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
    public class SellStuffBusinessDetailsResponse
    {
        [XmlElement(ElementName = "Discount", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string Discount { get; set; }

        [XmlElement(ElementName = "DocNumber", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string DocNumber { get; set; }

        [XmlElement(ElementName = "HSCode", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string HSCode { get; set; }

        [XmlElement(ElementName = "MeasurementUnit_ID", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string MeasurementUnit_ID { get; set; }

        [XmlElement(ElementName = "MeasurementUnit_Title", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string MeasurementUnit_Title { get; set; }

        [XmlElement(ElementName = "Price", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string Price { get; set; }

        [XmlElement(ElementName = "Production_Type", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string Production_Type { get; set; }

        [XmlElement(ElementName = "SellDetail_ID", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string SellDetail_ID { get; set; }

        [XmlElement(ElementName = "SellTRDId", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string SellTRDId { get; set; }

        [XmlElement(ElementName = "StuffClass_ID", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string StuffClass_ID { get; set; }

        [XmlElement(ElementName = "StuffClass_Title", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string StuffClass_Title { get; set; }

        [XmlElement(ElementName = "StuffGroup_ID", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string StuffGroup_ID { get; set; }

        [XmlElement(ElementName = "StuffGroup_Title", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string StuffGroup_Title { get; set; }

        [XmlElement(ElementName = "Stuff_Code", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string Stuff_Code { get; set; }

        [XmlElement(ElementName = "Stuff_Count", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string Stuff_Count { get; set; }

        [XmlElement(ElementName = "Stuff_Title", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string Stuff_Title { get; set; }

        [XmlElement(ElementName = "Stuff_TotalWeight", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string Stuff_TotalWeight { get; set; }

        [XmlElement(ElementName = "Stuff_UnitWeight", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string StuffUnitWeight { get; set; }

        [XmlElement(ElementName = "VAT", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string VAT { get; set; }

        [XmlElement(ElementName = "Stuff_ISIC", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string StuffIsic { get; set; }
    }

    [XmlRoot(ElementName = "sell_Stuff_BusinessDetailsmodel", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
    public class SellStuffBusinessDetailsResponsemodels
    {
        [XmlElement(ElementName = "Sell_Stuff_BusinessDetailsmodel", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public List<SellStuffBusinessDetailsResponse> SellStuffBusinessDetailsResponse { get; set; }
    }
}
