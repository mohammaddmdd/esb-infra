

namespace Mediator.Ex.SamaCheque.EditBeneficiary.Models
{
    public class OutputRequest
    {
        internal static string Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:cbi=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"">
                        <soapenv:Header/>
                            <soapenv:Body>
                                <tem:EditBeneficiary>
                                    <tem:requestInfo>{inputRequest.RequestInfo}</tem:requestInfo>
                                    <tem:customer>
                                        <cbi:Gender>{inputRequest.Customer.Gender}</cbi:Gender>
                                        <cbi:NationalId>{inputRequest.Customer.NationalId}</cbi:NationalId>
                                        <cbi:PersonType>{inputRequest.Customer.PersonType}</cbi:PersonType>
                                        <cbi:ShahabId>{inputRequest.Customer.ShahabId}</cbi:ShahabId>
                                        <cbi:IdCheque>{inputRequest.Customer.IdCheque}</cbi:IdCheque>
                                    </tem:customer>
                                </tem:EditBeneficiary>
                            </soapenv:Body>
                       </soapenv:Envelope>";
        }
    }
}
