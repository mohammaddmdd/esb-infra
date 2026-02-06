namespace Mediator.Ex.Rate.GetRates.Models
{
    public class OutputRequest
    {
        public static string Set(InputRequest inputRequest, string username, string password)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            var soapInput = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:int=""http://internetservice.rate.cbi/"">
                                   <soapenv:Header/>
                                   <soapenv:Body>
                                      <int:getRates>
                                         <arg0>
                                            <date>{inputRequest.Date}</date>
                                            <password>{password}</password>
                                            <persianDate>{inputRequest.PersianDate}</persianDate>
                                            <userName>{username}</userName>
                                         </arg0>
                                      </int:getRates>
                                   </soapenv:Body>
                                </soap:Envelope>";

            return soapInput;
        }
    }
}
