namespace Mediator.Ex.Newspaper.SearchNews.Models
{
    public class InputRequest
    {
        public string CompanyNationalID { get; set; }
        public string CompanySabtNumber { get; set; }
        public string NationalID { get; set; }
        public string Zipcode { get; set; }
        public string DateFrom { get; set; }
        public string DateEnd { get; set; }

    }
}
