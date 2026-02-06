namespace Mediator.News.SearchNews
{
    public class Request
    {
        public string CompanyNationalID { get; set; }
        public string CompanySabtNumber { get; set; }
        public string NationalID { get; set; }
        public string Zipcode { get; set; }
        public Date Date { get; set; }

    }

    public class Date
    {
        public string From { get; set; }
        public string End { get; set; }

    }
}
