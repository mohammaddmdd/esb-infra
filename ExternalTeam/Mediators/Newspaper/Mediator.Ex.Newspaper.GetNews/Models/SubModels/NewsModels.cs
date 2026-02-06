using System.Xml.Serialization;

namespace Mediator.Ex.Newspaper.GetNews.Models.SubModels
{
    public class NewsResponse
    {
        [XmlElement("CDate")]
        public string CDate { get; set; }

        [XmlElement("Batel")]
        public string Batel { get; set; }

        [XmlElement("RefNumberType")]
        public string RefNumberType { get; set; }

        [XmlElement("CityName")]
        public string CityName { get; set; }

        [XmlElement("CityCode")]
        public string CityCode { get; set; }

        [XmlElement("NewsText")]
        public string NewsText { get; set; }

        [XmlElement("Code")]
        public string Code { get; set; }

        [XmlElement("ReferenceNumber")]
        public string ReferenceNumber { get; set; }

        [XmlElement("IndikatorNumber")]
        public string IndikatorNumber { get; set; }

        [XmlElement("NewsType")]
        public string NewsType { get; set; }

        [XmlElement("NewsTypeCode")]
        public string NewsTypeCode { get; set; }

        [XmlElement("City")]
        public string City { get; set; }

        [XmlElement("NewsStatus")]
        public string NewsStatus { get; set; }

        [XmlElement("NewsPaperNo")]
        public string NewsPaperNo { get; set; }

        [XmlElement("PersianNDate")]
        public string PersianNDate { get; set; }

        [XmlElement("NewsDate")]
        public string NewsDate { get; set; }

        [XmlElement("Signed")]
        public string Signed { get; set; }

        [XmlElement("PicFile")]
        public string PicFile { get; set; }

        [XmlElement("NPDate")]
        public string NPDate { get; set; }

        [XmlElement("CompanySabtNumber")]
        public string CompanySabtNumber { get; set; }

        [XmlElement("CompanyName")]
        public string CompanyName { get; set; }

        [XmlElement("CompanyNationalID")]
        public string CompanyNationalID { get; set; }

        [XmlElement("NPPersianDate")]
        public string NPPersianDate { get; set; }

        [XmlElement("PageNumber")]
        public string PageNumber { get; set; }

        [XmlElement("CreateDate")]
        public string CreateDate { get; set; }

        [XmlElement("CityType")]
        public string CityType { get; set; }

        [XmlElement("CompanyCode")]
        public string CompanyCode { get; set; }

        [XmlElement("NewsTitle")]
        public string NewsTitle { get; set; }
        public string NationalId { get; set; } // delete it 
    }
    public class News
    {
        public string NationalId { get; set; }
        public string CDate { get; set; }

        public string Batel { get; set; }

        public string RefNumberType { get; set; }

        public string CityName { get; set; }

        public string CityCode { get; set; }

        public string NewsText { get; set; }

        public string Code { get; set; }

        public string ReferenceNumber { get; set; }

        public string IndikatorNumber { get; set; }

        public string NewsType { get; set; }

        public string NewsTypeCode { get; set; }

        public string City { get; set; }

        public string NewsStatus { get; set; }

        public string NewsPaperNo { get; set; }

        public string PersianNDate { get; set; }

        public string NewsDate { get; set; }

        public string Signed { get; set; }

        public string PicFile { get; set; }

        public string NPDate { get; set; }

        public string CompanySabtNumber { get; set; }

        public string CompanyName { get; set; }

        public string CompanyNationalID { get; set; }

        public string NewsPaperPersianDate { get; set; }

        public string PageNumber { get; set; }

        public string CreateDate { get; set; }

        public string CityType { get; set; }

        public string CompanyCode { get; set; }

        public string NewsTitle { get; set; }

        public static News Create(NewsResponse response)
        {
            if (response == null)

                return null;

            return new News
            {
                Code = response.Code,
                ReferenceNumber = response.ReferenceNumber,
                IndikatorNumber = response.IndikatorNumber,
                NewsType = response.NewsType,
                City = response.City,
                CityCode = response.CityCode,
                NewsStatus = response.NewsStatus,
                NewsPaperNo = response.NewsPaperNo,
                PersianNDate = response.PersianNDate,
                NewsDate = response.NewsDate,
                Signed = response.Signed,
                PicFile = response.PicFile,
                NPDate = response.NPDate,
                CompanySabtNumber = response.CompanySabtNumber,
                CompanyNationalID = response.CompanyNationalID,
                NewsPaperPersianDate = response.NPPersianDate,
                PageNumber = response.PageNumber,
                CreateDate = response.CreateDate,
                CityType = response.CityType,
                CompanyCode = response.CompanyCode,
                NewsTitle = response.NewsTitle,
                CompanyName = response.CompanyName,
                CDate = response.CDate,
                Batel = response.Batel,
                RefNumberType = response.RefNumberType,
                CityName = response.CityName,
                NewsText = response.NewsText,
                NewsTypeCode = response.NewsTypeCode,
                NationalId = response.NationalId
            };

        }
    }
}

