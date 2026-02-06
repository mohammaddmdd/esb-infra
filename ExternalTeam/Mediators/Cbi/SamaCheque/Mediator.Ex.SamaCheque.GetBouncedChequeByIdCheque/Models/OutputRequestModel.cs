namespace Mediator.Ex.SamaCheque.GetBouncedChequeByIdCheque.Models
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
                         <tem:GetBouncedChequeByIdCheque>
                             <tem:requestInfo>{inputRequest.RequestInfo}</tem:requestInfo>
                             <tem:idCheque>
                                <cbi:IdCheque>{inputRequest.IdCheque}</cbi:IdCheque>
                             </tem:idCheque>
                         </tem:GetBouncedChequeByIdCheque>
                         </soapenv:Body>
                        </soapenv:Envelope>";
        }
    }
}
