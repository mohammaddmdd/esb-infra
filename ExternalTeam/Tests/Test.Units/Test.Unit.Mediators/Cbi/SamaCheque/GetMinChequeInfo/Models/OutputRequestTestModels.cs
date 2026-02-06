
namespace Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Models
{
    internal class OutputRequestTest
    {
        public static string Create(InputRequestTest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"" xmlns:cbi=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"">
   <soapenv:Header/>
   <soapenv:Body>
      <tem:GetMinimumChequeInfoByIdCheque>
         <tem:requestInfo>{inputRequest.RequestInfo}</tem:requestInfo>
         <tem:idCheque>
            <cbi:IdCheque>{inputRequest.IdCheque}</cbi:IdCheque>
         </tem:idCheque>
      </tem:GetMinimumChequeInfoByIdCheque>
   </soapenv:Body>
</soapenv:Envelope>";
        }
    }
}
