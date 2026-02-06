
namespace Mediator.Ex.SamaCheque.EditAmount.Models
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
                            <tem:EditAmount>
                            <tem:requestInfo>{inputRequest.RequestInfo}</tem:requestInfo>
                            <tem:model>
                            <cbi:IdCheque>{inputRequest.EditAmount.IdCheque}</cbi:IdCheque>
                            <cbi:Amount>{inputRequest.EditAmount.Amount}</cbi:Amount>
                            <cbi:BankCode>{inputRequest.EditAmount.BankCode}</cbi:BankCode>
                            <cbi:BouncedAmount>{inputRequest.EditAmount.BouncedAmount}</cbi:BouncedAmount>
                            </tem:model>
                            </tem:EditAmount>
                        </soapenv:Body>
                     </soapenv:Envelope>";
        }
    }
}
