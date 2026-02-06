
namespace Mediator.Harim.General.Models.SubModels
{
    public class SecurityApp
    {
        public string Body { get; set; }
        public string Url { get; set; }

        public static SecurityApp Create(string acquiryOutputRequest, string harimUrl)
        {
            return new SecurityApp()
            {
                Body = acquiryOutputRequest,
                Url = harimUrl
            };
        }
    }
}
