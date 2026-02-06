namespace Mediator.Ex.Samat.GetEstelamRqNo.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            return $@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                       <soapenv:Header/>
                       <soapenv:Body>
                          <tem:GetEstelamRqNo>
                             <tem:estlmId>{inputRequest.EstlmId}</tem:estlmId>
                             <tem:requestNum>{inputRequest.RequestNum}</tem:requestNum>
                             <tem:bankCode>{inputRequest.BankCode}</tem:bankCode>
                             <tem:shobeCode>{inputRequest.ShobeCode}</tem:shobeCode>
                          </tem:GetEstelamRqNo>
                       </soapenv:Body>
                    </soapenv:Envelope>";
        }
    }
}
