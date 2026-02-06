namespace Mediator.Sejam.SejamServiceCall
{
    public class SejamResponseModel
    {
        public Data data { get; set; }
        public Meta meta { get; set; }
        public Error error { get; set; }
    }

    public class Data
    {
        public string accessToken { get; set; }
        public string ttl { get; set; }
    }

    public class Meta
    {
        public string location { get; set; }
        public string nextUrl { get; set; }
        public string message { get; set; }
        public string descriptor { get; set; }
    }

    public class Error 
    {
        public string errorCode { get; set; }
        public string customMessage { get; set; }
        public string exception { get; set; }

    }
}
