namespace Mediator.Harim.General.v2.Models.SubModels
{
    public class SecurityAppInput
    {
        public string Url { get; set; }
        public string Body { get; set; }

        public static SecurityAppInput Create(string body, string url)
        {
            if (string.IsNullOrWhiteSpace(body) || string.IsNullOrWhiteSpace(url))
                return null;
            return new SecurityAppInput()
            {
                Body = body,
                Url = url
            };

        }
    }
}
