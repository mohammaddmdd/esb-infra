using System;

namespace Mediator.Ex.SamaCheque.DoClear.Models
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
                         <tem:DoClear>
                         <tem:requestInfo>{inputRequest.RequestInfo}</tem:requestInfo>
                             <tem:model>
                             <cbi:ClearedBankCode>{inputRequest.DoClear.ClearedBankCode}</cbi:ClearedBankCode>
                             <cbi:ClearedBranch>{inputRequest.DoClear.ClearedBranch}</cbi:ClearedBranch>
                             <cbi:ClearedDate>{inputRequest.DoClear.ClearedDate}</cbi:ClearedDate>
                             <cbi:ClearedType>{inputRequest.DoClear.ClearedType}</cbi:ClearedType>
                             <cbi:IdCheque>{inputRequest.DoClear.IdCheque}</cbi:IdCheque>
                             </tem:model>
                         </tem:DoClear>
                         </soapenv:Body>
                        </soapenv:Envelope>";
        }
    }
}
