using System.Text;

namespace Mediator.Ex.SamaCheque.EditCheque.Models
{
    public class SamaRequest
    {
        internal static string GenerateXMLRequest(RequestModel requestModel)
        {

            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:cbi=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:arr=""http://schemas.microsoft.com/2003/10/Serialization/Arrays"">
                           <soapenv:Header/>
                           <soapenv:Body>
                              <tem:EditCheque>
                                 <tem:requestInfo>{requestModel.RequestInfo}</tem:requestInfo>
                                 <tem:model>
                                    <cbi:IdCheque>{requestModel.EditCheque.IdCheque}</cbi:IdCheque>
                                    <cbi:BankCode>{requestModel.EditCheque.BankCode}</cbi:BankCode>
                                    <cbi:BouncedDate>{requestModel.EditCheque.BouncedDate}</cbi:BouncedDate>
                                    <cbi:BouncedReason>{AppendBouncedReason(requestModel)}</cbi:BouncedReason>           
                                    <cbi:BranchBounced>{requestModel.EditCheque.BranchBounced}</cbi:BranchBounced>           
                                    <cbi:BranchOrigin>{requestModel.EditCheque.BranchOrigin}</cbi:BranchOrigin>            
                                    <cbi:ChannelKind>{requestModel.EditCheque.ChannelKind}</cbi:ChannelKind>{(requestModel.EditCheque.ClearInfo != null ?
                                     $@"<cbi:ClearInfo>              
                                       <cbi:ClearedBankCode>{requestModel.EditCheque.ClearInfo.ClearedBankCode}</cbi:ClearedBankCode>              
                                       <cbi:ClearedBranch>{requestModel.EditCheque.ClearInfo.ClearedBranch}</cbi:ClearedBranch>              
                                       <cbi:ClearedDate>{requestModel.EditCheque.ClearInfo.ClearedDate}</cbi:ClearedDate>              
                                       <cbi:ClearedType>{requestModel.EditCheque.ClearInfo.ClearedType}</cbi:ClearedType>
                                    </cbi:ClearInfo>"
                                     : string.Empty)}<cbi:CurrencyCode>{requestModel.EditCheque.CurrencyCode}</cbi:CurrencyCode>          
                                    <cbi:CurrencyRate>{requestModel.EditCheque.CurrencyRate}</cbi:CurrencyRate>            
                                    <cbi:DeadlineDate>{requestModel.EditCheque.DeadlineDate}</cbi:DeadlineDate>           
                                    <cbi:IBAN>{requestModel.EditCheque.IBAN}</cbi:IBAN>           
                                    <cbi:LetterDate>{requestModel.EditCheque.LetterDate}</cbi:LetterDate>           
                                    <cbi:LetterNumber>{requestModel.EditCheque.LetterNumber}</cbi:LetterNumber>           
                                    <cbi:Serial>{requestModel.EditCheque.Serial}</cbi:Serial>
                                    
                                 </tem:model>
                              </tem:EditCheque>
                           </soapenv:Body>
                        </soapenv:Envelope>";

        }
        public static string AppendBouncedReason(RequestModel requestModel)
        {
            var bouncedReason = requestModel.EditCheque.BouncedReason;

            var bouncedReasonString = new StringBuilder();
            foreach (var item in bouncedReason)
                bouncedReasonString.AppendLine($@"<arr:int>{item}</arr:int>");

            return bouncedReasonString.ToString();
        }
    }
}
