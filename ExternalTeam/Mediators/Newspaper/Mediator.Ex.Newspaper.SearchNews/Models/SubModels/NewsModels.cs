

namespace Mediator.Ex.Newspaper.SearchNews.Models.SubModels
{
    public class NewsResponse
    {
        public string Code { get; set; }
        public string NewsType { get; set; }
        public string CompanyNationalID { get; set; }
        public string NPPersianDate { get; set; }
        public string NewsTypeCode { get; set; }
    }
    public class News
    {
        public string Code { get; set; }
        public string NewsType { get; set; }
        public string CompanyNationalID { get; set; }
        public string NewsPaperPersianDate { get; set; }
        public string NewsTypeCode { get; set; }

        public static News Create(NewsResponse response)
        {
            if (response == null)

                return null;

            return new News
            {
                Code = response.Code,
                CompanyNationalID = response.CompanyNationalID,
                NewsPaperPersianDate = response.NPPersianDate,
                NewsTypeCode = response.NewsTypeCode,
                NewsType = response.NewsType
            };

        }
    }
}

