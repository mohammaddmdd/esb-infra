
namespace Mediator.Ex.Rate.GetRatesWithCbiCode.Models
{
    public class OutputRequest
    {
        public static string Set(InputRequest inputRequest, string username, string password)
        {
            if (inputRequest == null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;
            return $@"<soap:Envelope xmlns:soap=""http://www.w3.org/2003/05/soap-envelope"" xmlns:out=""http://outboundservice.rateservice.mp03.saderat.cbi/"">
                       <soap:Header/>
                       <soap:Body>
                          <out:getRatesWithCbiCode>        
                             <arg0>
                                <date>{inputRequest.Date}</date>
                                <persianDate>{inputRequest.PersianDate}</persianDate>
                                <userName>{username}</userName>
                                <password>{password}</password>
                                <payType>{inputRequest.PayType}</payType>
                             </arg0>
                          </out:getRatesWithCbiCode>
                       </soap:Body>
                    </soap:Envelope>";
        }
    }
}
