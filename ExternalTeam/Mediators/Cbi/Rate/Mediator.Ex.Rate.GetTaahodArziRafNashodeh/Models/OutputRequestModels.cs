namespace Mediator.Ex.Rate.GetTaahodArziRafNashodeh.Models
{
    public class OutputRequest
    {
        public static string Set(InputRequest inputRequest, string username, string password)
        {
            if (inputRequest == null || string.IsNullOrEmpty(inputRequest.ShenasehMelliOrShomarehKartBazargani) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:web=""http://webservice/""> 
	                    <soapenv:Header/>
		                    <soapenv:Body>
		                    <web:getTaahodArziRafNashodehList>
			                    <shenasehMelliOrShomarehKartBazarganiList>{inputRequest.ShenasehMelliOrShomarehKartBazargani}</shenasehMelliOrShomarehKartBazarganiList>
			                    <username>{username}</username>
			                    <password>{password}</password>
		                    </web:getTaahodArziRafNashodehList>
	                    </soapenv:Body>
                    </soapenv:Envelope>";
        }
    }
}
