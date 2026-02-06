
namespace Mediator.Ex.CbiLoan.CustomerReceptionVC.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            return @$"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                       <soapenv:Header/>
                       <soapenv:Body>
                          <tem:CustomerReceptionVC>
                             <tem:PIDNo>{inputRequest.PIDNo}</tem:PIDNo>
                             <tem:CIDNo>{inputRequest.CIDNo}</tem:CIDNo>
                             <tem:TraceCD>{inputRequest.TraceCD}</tem:TraceCD>
                          </tem:CustomerReceptionVC>
                       </soapenv:Body>
                    </soapenv:Envelope>";
        }
    }
}
