namespace Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models
{
    public class OutputRequest
    {
        internal static string Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;
            return
                $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:cbi=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"">
									<soapenv:Header/>
									<soapenv:Body>
										<tem:GetBouncedChequesByPersonInfo>
         <tem:requestInfo>{inputRequest.RequestInfo}</tem:requestInfo>
         <tem:personInfo>
            <cbi:NationalId>{inputRequest.PersonInfo.NationalId}</cbi:NationalId>
            <cbi:PersonType>{inputRequest.PersonInfo.PersonType}</cbi:PersonType>
         </tem:personInfo>
      </tem:GetBouncedChequesByPersonInfo>
									</soapenv:Body>
						        </soapenv:Envelope>";
                
               
        }
    }
}
