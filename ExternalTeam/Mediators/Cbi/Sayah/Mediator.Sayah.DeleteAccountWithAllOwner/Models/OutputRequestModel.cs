namespace Mediator.Sayah.DeleteAccountWithAllOwner.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest input)
        {
            if (input == null) return null;

            var sayahRequest = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                            <soapenv:Header/>
                            <soapenv:Body>
                               <tem:DeleteAccountWithAllOwner>
                                  <tem:bankCode>{input.BankCode}</tem:bankCode>
                                  <tem:followCode>{input.FollowCode}</tem:followCode>
                                  <tem:shebaId>{input.ShebaId}</tem:shebaId>
                               </tem:DeleteAccountWithAllOwner>
                            </soapenv:Body>
                         </soapenv:Envelope>";

            return sayahRequest;
        }
    }
}
