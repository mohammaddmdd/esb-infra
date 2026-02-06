namespace Mediator.IPG.GetStatement.Models
{
    public class OutputRequest
    {
        public static string Set(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return $@"<?xml version=""1.0"" encoding=""utf-8""?>
                      <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                        <soap:Body>
                          <GetStatement xmlns=""http://gateway.fanap.co.ir/"">
                            <cardnumber>{inputRequest.CardNumber}</cardnumber>
                            <pin2>{inputRequest.Pin2}</pin2>
                            <cvv2>{inputRequest.Cvv2}</cvv2>
                            <expireMonth>{inputRequest.ExpireMonth}</expireMonth>
                            <expireYear>{inputRequest.ExpireYear}</expireYear>
                            <email>{inputRequest.Email ?? string.Empty}</email>
                            <clientIP>{inputRequest.ClientIP ?? string.Empty}</clientIP>
                            <loadCard>0</loadCard>
                            <terminal>{inputRequest.Terminal}</terminal>
                            <appName>{inputRequest.AppName ?? string.Empty}</appName>
                            <cardHolderMobileNo>{inputRequest.CardHolderMobileNo ?? string.Empty}</cardHolderMobileNo>
                          </GetStatement>
                        </soap:Body>
                      </soap:Envelope>";
        }
    }
}
