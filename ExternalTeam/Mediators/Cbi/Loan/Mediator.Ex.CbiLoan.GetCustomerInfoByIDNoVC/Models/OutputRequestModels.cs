namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoVC.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            return $@"
                    <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tem=""http://tempuri.org/"">
                     <soapenv:Header/>
                     <soapenv:Body>
                        <tem:GetCustomerInfoByIDNoVC>
                            <tem:PIDNo>{inputRequest.PIDNo}</tem:PIDNo> 
                            <tem:CIDNo>{inputRequest.CIDNo}</tem:CIDNo> 
                            <tem:TraceCD>{inputRequest.TraceCD}</tem:TraceCD> 
                        </tem:GetCustomerInfoByIDNoVC>
                     </soapenv:Body>
                    </soapenv:Envelope>";
        }
    }
}
