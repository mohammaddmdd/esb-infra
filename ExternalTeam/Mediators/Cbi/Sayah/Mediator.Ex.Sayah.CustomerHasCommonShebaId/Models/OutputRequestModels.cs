namespace Mediator.Ex.Sayah.CustomerHasCommonShebaId.Models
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
                            <tem:CustomerHasCommonShebaId>
                                <tem:accountOwnerType>{inputRequest.AccountOwnerType}</tem:accountOwnerType>
                                <tem:nationalId>{(!string.IsNullOrWhiteSpace(inputRequest.NationalId) ? inputRequest.NationalId : "0")}</tem:nationalId>
                                <tem:legalId>{(!string.IsNullOrWhiteSpace(inputRequest.LegalId) ? inputRequest.LegalId : "0")}</tem:legalId>
                                <tem:shebaId>{inputRequest.ShebaId}</tem:shebaId>
                            </tem:CustomerHasCommonShebaId>
                        </soapenv:Body>
                    </soapenv:Envelope>";
        }
    }
}
