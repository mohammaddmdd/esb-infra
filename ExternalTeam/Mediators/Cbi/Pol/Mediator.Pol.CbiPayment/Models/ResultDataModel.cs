
namespace Mediator.Pol.CbiPayment.Models
{
    public class ResultData
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public string DateTimeGregorian { get; set; }
        public string DateTimeSolar { get; set; }        

        public static ResultData Set(Response response)
        {
            if (response == null)
                return null;

            return new ResultData
            {
                StatusCode = response.StatusCode,
                Message = response.Message,
                DateTimeGregorian = response.GregorianDate,
                DateTimeSolar = response.SolarDate,                
            };
        }
    }

    public class ResultDataIncludeAcceptanceDateTime: ResultData
    {        
        public string AcceptanceDateTime { get; set; }

        public static ResultData Set(Response response, string acceptanceDateTime)
        {
            if (response == null)
                return null;

            return new ResultDataIncludeAcceptanceDateTime
            {
                StatusCode = response.StatusCode,
                Message = response.Message,
                DateTimeGregorian = response.GregorianDate,
                DateTimeSolar = response.SolarDate,
                AcceptanceDateTime = acceptanceDateTime
            };
        }
    }
}
