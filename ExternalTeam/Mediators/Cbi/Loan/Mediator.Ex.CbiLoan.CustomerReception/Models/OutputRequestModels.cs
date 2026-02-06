
namespace Mediator.Ex.CbiLoan.CustomerReception.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            return @$"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                       <soapenv:Header/>
                       <soapenv:Body>
                          <tem:CustomerReception>
                             <tem:IDNo>{inputRequest.IDNo}</tem:IDNo>
                             <tem:TraceCD>{inputRequest.TraceCD}</tem:TraceCD>
                          </tem:CustomerReception>
                       </soapenv:Body>
                    </soapenv:Envelope>";
        }
    }
}
