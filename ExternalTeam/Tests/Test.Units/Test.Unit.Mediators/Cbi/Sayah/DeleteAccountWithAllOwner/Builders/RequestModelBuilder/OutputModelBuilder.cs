using Test.Unit.Mediators.Cbi.Sayah.DeleteAccountWithAllOwner.Models;

namespace Test.Unit.Mediators.Cbi.Sayah.DeleteAccountWithAllOwner.Builders.RequestModelBuilder
{
    public class OutputModelBuilder
    {
        public static string Create(InputRequestTest ValidModel)
        {
            var sayahRequest = $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                            <soapenv:Header/>
                            <soapenv:Body>
                               <tem:DeleteAccountWithAllOwner>
                                  <tem:bankCode>{ValidModel.BankCode}</tem:bankCode>
                                  <tem:followCode>{ValidModel.FollowCode}</tem:followCode>
                                  <tem:shebaId>{ValidModel.ShebaId}</tem:shebaId>
                               </tem:DeleteAccountWithAllOwner>
                            </soapenv:Body>
                         </soapenv:Envelope>";

            return sayahRequest;
        }
    }
}
