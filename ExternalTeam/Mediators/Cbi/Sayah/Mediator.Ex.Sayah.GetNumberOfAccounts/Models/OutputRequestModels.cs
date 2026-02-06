namespace Mediator.Ex.Sayah.GetNumberOfAccounts.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            if (inputRequest is null) 
                return null;
            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                       <soapenv:Header/>
                       <soapenv:Body>
                          <tem:GetNumberOfAccounts>
                             <tem:nationalOrLegalID>{inputRequest.NationalOrLegalId}</tem:nationalOrLegalID>
                             <tem:customerType>{inputRequest.CustomerType}</tem:customerType>
                          </tem:GetNumberOfAccounts>
                       </soapenv:Body>
                    </soapenv:Envelope>";          
        }
    }
}
