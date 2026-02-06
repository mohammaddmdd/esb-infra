namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIdNo.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;
            return @$"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                    <soapenv:Header/>
                    <soapenv:Body>
                       <tem:GetCustomerInfoByIDNo>
                          <tem:IDNo>{inputRequest.IDNo}</tem:IDNo>
                          <tem:TraceCD>{inputRequest.TraceCD}</tem:TraceCD>
                       </tem:GetCustomerInfoByIDNo>
                    </soapenv:Body>
                </soapenv:Envelope>";
        }
    }
}
