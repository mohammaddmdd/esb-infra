namespace Mediator.Ipg.CardAuthenticateFromSwitch.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return $@"<?xml version=""1.0"" encoding=""utf-8""?>
                      <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                      <soap:Body>
                      <CardAuthenticateFromSwitch xmlns=""http://gateway.fanap.co.ir/"">
                      <cardnumber>{inputRequest.CardNumber ?? string.Empty}</cardnumber>
                      <pin2>{inputRequest.Pin2 ?? string.Empty}</pin2>
                      <cvv2>{inputRequest.Cvv2 ?? string.Empty}</cvv2>
                      <expireMonth>{inputRequest.ExpireMonth ?? 0}</expireMonth>
                      <expireYear>{inputRequest.ExpireYear ?? 0}</expireYear>
                      <eMail>{inputRequest.Email}</eMail>               
                      <clientIP>{inputRequest.ClientIP}</clientIP>
                      <loadCard>0</loadCard>
                      <track2>{inputRequest.Track2 ?? string.Empty}</track2>
                      <pin1>{inputRequest.Pin1 ?? string.Empty}</pin1>
                      <terminal>{inputRequest.Terminal}</terminal>
                      <appName>{inputRequest.AppName}</appName>
                      <cardHolderMobileNo>{inputRequest.CardHolderMobileNo}</cardHolderMobileNo>
                     {(inputRequest.MerchantId != null ? $"<merchantId>{inputRequest.MerchantId}</merchantId>" : string.Empty)}
                     {(inputRequest.TerminalId != null ? $"<terminalId>{inputRequest.TerminalId}</terminalId>" : string.Empty)}                                      
                      </CardAuthenticateFromSwitch>
                      </soap:Body>
                      </soap:Envelope>";
        }
    }
}
